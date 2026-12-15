// Слоти віртуальних методів будуються відображенням зі справжніх типів,
// а результат кожного виклику — те, що повернув runtime.
using System.Reflection;

namespace CallViz;

public static class Dispatch
{
    private static class Vs
    {
        public class Person { public virtual string Role() => "людина"; }

        public class Student : Person { public override string Role() => "студент"; }

        public class Teacher : Person { public new string Role() => "викладач"; }
    }

    private static class Base
    {
        public class Person
        {
            public virtual string Role() => "людина";

            public string Greet() => $"Вітаю, я {Role()}.";
        }

        public class Student : Person { public override string Role() => "студент"; }
    }

    private static class Levels
    {
        public class Person { public virtual string Role() => "людина"; }

        public class Student : Person { public override string Role() => "студент"; }

        public class GraduateStudent : Student { public override string Role() => "аспірант"; }

        public class Listener : Student { }
    }

    private static TypeView Describe(Type type)
    {
        var chain = new Stack<Type>();

        for (Type? t = type; t is not null && t != typeof(object); t = t.BaseType)
        {
            chain.Push(t);
        }

        var slots = new Dictionary<string, MethodInfo>();
        var plain = new List<MethodInfo>();

        foreach (Type t in chain)
        {
            foreach (MethodInfo method in t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                if (method.IsVirtual)
                {
                    slots[Label(method.GetBaseDefinition())] = method;
                }
                else
                {
                    plain.Add(method);
                }
            }
        }

        object instance = Activator.CreateInstance(type)!;
        string Returns(MethodInfo method) => (string)method.Invoke(instance, null)!;

        return new TypeView(
            type.Name,
            type.BaseType == typeof(object) ? null : type.BaseType!.Name,
            slots.Select(s => new SlotView(s.Key, Label(s.Value), Returns(s.Value))).ToList(),
            plain.Select(m => new SlotView(Label(m), Label(m), Returns(m))).ToList());
    }

    private static string Label(MethodInfo method) => $"{method.DeclaringType!.Name}.{method.Name}";

    private static string Impl(List<TypeView> types, string type, string slot) =>
        types.Single(t => t.Name == type).Slots.Single(s => s.Id == slot).Impl;

    // ---- override-vs-new.cs -------------------------------------------------------

    private const string VsCode = """
        Person overridden = new Student();
        Person hidden = new Teacher();

        Console.WriteLine($"override через Person: {overridden.Role()}");
        Console.WriteLine($"new через Person:      {hidden.Role()}");
        Console.WriteLine($"new через Teacher:     {((Teacher)hidden).Role()}");
        """;

    public static Scene OverrideAndNew()
    {
        var r = new Recorder("override-new", "override і new", "dispatch", VsCode);
        List<TypeView> types = [Describe(typeof(Vs.Person)), Describe(typeof(Vs.Student)), Describe(typeof(Vs.Teacher))];
        DispatchView View(string? variable = null, string? @static = null, string? obj = null, string? slot = null, string? target = null, string? stage = null, string? result = null) =>
            new(variable, @static, types, obj, slot, target, stage, result);

        r.Add("Person overridden", "У кожного типу є слоти віртуальних методів. override записує свою реалізацію в наявний слот, а new створює окремий метод поза ним.", dispatch: View());

        Vs.Person overridden = new Vs.Student();
        Vs.Person hidden = new Vs.Teacher();

        void Virtual(string variable, string obj, string at, string label, string result, string runNote)
        {
            const string slot = "Person.Role";
            string target = Impl(types, obj, slot);
            r.Add(at, $"Компілятор бачить лише тип змінної {variable}: Person. Role у ньому віртуальний, тож реалізацію виберуть під час виконання.",
                dispatch: View(variable, "Person", obj, slot, Impl(types, "Person", slot), "compile"));
            r.Add(at, runNote, dispatch: View(variable, "Person", obj, slot, target, "run"));
            r.Out.Add($"{label}{result}");
            r.Add(at, $"Виконався {target}.", dispatch: View(variable, "Person", obj, slot, target, "done", result));
        }

        Virtual("overridden", "Student", "override через Person", "override через Person: ", overridden.Role(),
            "Об'єкт — Student. У його слоті Person.Role лежить Student.Role.");
        Virtual("hidden", "Teacher", "new через Person", "new через Person:      ", hidden.Role(),
            "Об'єкт — Teacher, але new цей слот не займав: у ньому й далі Person.Role.");

        const string at = "new через Teacher";
        r.Add(at, "Тепер вираз має тип Teacher. У Teacher є власний Role, не віртуальний: компілятор вибирає його одразу за типом.",
            dispatch: View("(Teacher)hidden", "Teacher", "Teacher", "Teacher.Role", "Teacher.Role", "compile"));
        string direct = ((Vs.Teacher)hidden).Role();
        r.Out.Add($"new через Teacher:     {direct}");
        r.Add(at, "Той самий об'єкт, інший результат: для new усе вирішує тип виразу.",
            dispatch: View("(Teacher)hidden", "Teacher", "Teacher", "Teacher.Role", "Teacher.Role", "done", direct));

        return r.Check("override через Person: студент", "new через Person:      людина", "new через Teacher:     викладач");
    }

    // ---- inside-base.cs -----------------------------------------------------------

    private const string InsideCode = """
        Student student = new Student();
        student.Greet();

        Person person = new Person();
        person.Greet();

        class Person
        {
            public virtual string Role() => "людина";

            public void Greet() => Console.WriteLine($"Вітаю, я {Role()}.");
        }

        class Student : Person
        {
            public override string Role() => "студент";
        }
        """;

    public static Scene InsideBase()
    {
        var r = new Recorder("inside-base", "Виклик з базового", "dispatch", InsideCode);
        // Greet показано лише там, де його оголошено
        List<TypeView> types = [Describe(typeof(Base.Person)), Describe(typeof(Base.Student)) with { Plain = [] }];
        DispatchView View(string? variable = null, string? @static = null, string? obj = null, string? slot = null, string? target = null, string? stage = null, string? result = null) =>
            new(variable, @static, types, obj, slot, target, stage, result);

        r.Add("Student student", "Role віртуальний і має слот, Greet — звичайний метод, оголошений лише в Person.", dispatch: View());

        foreach (var (variable, type, greeting) in new[] { ("student", "Student", new Base.Student().Greet()), ("person", "Person", new Base.Person().Greet()) })
        {
            string at = $"{variable}.Greet();";
            r.Add(at, $"{variable}.Greet(): метод Greet один, він з Person.", dispatch: View(variable, type, type));
            r.Add("public void Greet()", "Усередині Greet виклик Role() означає this.Role(), а this — це наш об'єкт. Виклик віртуальний.",
                dispatch: View("this", "Person", type, "Person.Role", Impl(types, "Person", "Person.Role"), "compile"));
            r.Add("public void Greet()", $"Об'єкт — {type}, тож зі слота береться {Impl(types, type, "Person.Role")}.",
                dispatch: View("this", "Person", type, "Person.Role", Impl(types, type, "Person.Role"), "run"));
            r.Out.Add(greeting);
            r.Add("public void Greet()", "Базовий клас викликав перевизначену версію, хоча нічого не знає про похідні.",
                dispatch: View("this", "Person", type, "Person.Role", Impl(types, type, "Person.Role"), "done", type == "Student" ? "студент" : "людина"));
        }

        return r.Check("Вітаю, я студент.", "Вітаю, я людина.");
    }

    // ---- levels.cs ----------------------------------------------------------------

    private const string LevelsCode = """
        Person[] people = [new Student(), new GraduateStudent(), new Listener()];

        foreach (Person person in people)
        {
            Console.WriteLine($"{person.GetType().Name,-15} {person.Role()}");
        }
        """;

    public static Scene NearestOverride()
    {
        var r = new Recorder("levels", "Кілька рівнів", "dispatch", LevelsCode);
        List<TypeView> types =
        [
            Describe(typeof(Levels.Person)), Describe(typeof(Levels.Student)),
            Describe(typeof(Levels.GraduateStudent)), Describe(typeof(Levels.Listener)),
        ];
        DispatchView View(string? obj = null, string? target = null, string? stage = null, string? result = null) =>
            new(obj is null ? null : "person", obj is null ? null : "Person", types, obj, obj is null ? null : "Person.Role", target, stage, result);

        r.Add("Person[] people", "Масив типу Person тримає об'єкти трьох різних типів.", dispatch: View());
        Levels.Person[] people = [new Levels.Student(), new Levels.GraduateStudent(), new Levels.Listener()];

        foreach (Levels.Person person in people)
        {
            string type = person.GetType().Name;
            string target = Impl(types, type, "Person.Role");
            r.Add("person.Role()", $"person.Role(): об'єкт цього разу {type}. Дивимося в його слот Person.Role.", dispatch: View(type, target, "run"));
            string result = person.Role();
            r.Out.Add($"{type,-15} {result}");
            r.Add("person.Role()", type == "Listener"
                ? "Listener нічого не перевизначав, тому в його слоті реалізація Student."
                : $"Виконався {target}.", dispatch: View(type, target, "done", result));
        }

        return r.Check("Student         студент", "GraduateStudent аспірант", "Listener        студент");
    }
}
