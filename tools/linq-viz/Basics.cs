// Сцени для лекції «LINQ: фільтрація, проєкція, сортування»
namespace LinqViz;

record Pupil(string Name, string Group, int Score);

record Team(string Name, List<string> Students);

public static partial class Catalog
{
    public static SceneSet[] Basics() =>
    [
        new("pipeline", "Конвеєр запиту", PipelineStudents, PipelineWords),
        new("filter", "Фільтрація", Where, WhereTwice, WhereIndex, OfType, Cast),
        new("projection", "Проєкція", Select, SelectIndex, SelectMany, SelectManyResult),
        new("sorting", "Сортування", Order, OrderDescending, Reverse, OrderBy, OrderByDescending, ThenBy, ThenByDescending),
        new("parts", "Частини послідовності", Take, Skip, TakeLast, SkipLast, TakeRange, TakeWhile, SkipWhile, Chunk, Page),
        new("element", "Окремі елементи", First, FirstWhere, FirstOrDefault, Last, Single, SingleOrDefault, ElementAt, Index),
        new("checks", "Перевірки та підсумки", Any, All, Contains, Count, Sum, Min, Max, Average),
        new("execution", "Коли виконується запит", Deferred, Buffered, ToList, ToArray, ToHashSet, ToDictionary, ToDictionaryFail),
        new("generate", "Послідовності без колекції", Range, Repeat, Empty, Sequence, InfiniteSequence),
    ];

    // ---- конвеєр -------------------------------------------------------------

    private static Scene PipelineStudents()
    {
        Pupil[] students =
        [
            new("Богдан", "КН-22", 68), new("Ірина", "КН-21", 84), new("Марко", "КН-22", 77),
            new("Софія", "КН-21", 59), new("Олена", "КН-21", 91),
        ];

        var t = new Trace("students", "Відмінники")
            .From("students")
            .Then("Where", "s => s.Score >= 75")
            .Then("OrderByDescending", "s => s.Score")
            .Then("Select", "s => s.Name")
            .Memory("буфер сортування")
            .Output("names");

        var query = t.Source("students", students, s => $"{s.Name} {s.Score}")
            .Where(s =>
            {
                bool ok = s.Score >= 75;
                Token token = t.Find(s);
                t.Judge(token, 0, $"{s.Score} >= 75", ok, ok);

                if (ok)
                {
                    t.Move(token, "mem", state: "ok");
                    t.Add($"{s.Name} проходить у буфер: сортувати можна лише все разом", 1);
                }

                return ok;
            })
            .OrderByDescending(s =>
            {
                Key(t, s, s.Score.ToString(), "s.Score", 1);
                return s.Score;
            })
            .Select(t.Map<Pupil, string>(2, s => s.Name, s => $"{s.Name}.Name"));

        t.BeforeFirstOut = () =>
        {
            t.Reorder(students.Where(s => s.Score >= 75).OrderByDescending(s => s.Score));
            t.Add("Буфер відсортовано за спаданням бала", 1);
        };

        t.Start("Запит описано, але ще не виконано: жодна лямбда не викликалась.");
        t.Results(query);
        t.Finish("Готово: відібрано, впорядковано, взято імена. Список students не змінився.");

        return t.Check(students.Where(s => s.Score >= 75).OrderByDescending(s => s.Score).Select(s => s.Name));
    }

    private static Scene PipelineWords()
    {
        string[] words = ["яблуко", "груша", "ананас", "слива", "айва"];

        var t = new Trace("words", "Слова")
            .From("words")
            .Then("Where", "word => word.Length >= 5")
            .Then("OrderBy", "word => word.Length")
            .Then("Select", "word => word.ToUpper()")
            .Memory("буфер OrderBy");

        var query = t.Source("words", words)
            .Where(word =>
            {
                bool ok = word.Length >= 5;
                Token token = t.Find(word);
                t.Judge(token, 0, $"{word.Length} >= 5", ok, ok);

                if (ok)
                {
                    t.Move(token, "mem", state: "ok");
                    t.Add($"«{word}» чекає в буфері OrderBy", 1);
                }

                return ok;
            })
            .OrderBy(word =>
            {
                Key(t, word, word.Length.ToString(), "word.Length", 1);
                return word.Length;
            })
            .Select(t.Map<string, string>(2, w => w.ToUpper(), w => $"{w}.ToUpper()"));

        t.BeforeFirstOut = () =>
        {
            t.Reorder(words.Where(w => w.Length >= 5).OrderBy(w => w.Length));
            t.Add("Буфер відсортовано за довжиною; рівні зберегли порядок", 1);
        };

        t.Start("Запит описано, але ще не виконано: жодна лямбда не викликалась.");
        t.Results(query);
        t.Finish("Обидві форми запису — method syntax і query syntax — дають саме цей ланцюжок.");

        return t.Check(words.Where(w => w.Length >= 5).OrderBy(w => w.Length).Select(w => w.ToUpper()));
    }

    private static void Key(Trace t, object item, string key, string expression, int op)
    {
        Token token = t.Find(item);
        token.Sub = token.Sub.Length == 0 ? key : $"{token.Sub} · {key}";
        t.Highlight(token);
        t.Add($"Ключ сортування для {token.Label}: {key}", op, new CallInfo(op, expression, key, null));
    }

    // ---- фільтрація ----------------------------------------------------------

    private static Scene Where()
    {
        int[] numbers = [8, 3, 12, 5, 20, 7];
        var t = new Trace("where", "Where").From("numbers").Then("Where", "n => n % 2 == 0");

        t.Start();
        t.Results(t.Source("numbers", numbers).Where(t.Test<int>(0, n => n % 2 == 0, n => $"{n} % 2 == 0")));
        t.Finish("Джерело закінчилося: пройшли лише парні. Масив numbers не змінився.");

        return t.Check(numbers.Where(n => n % 2 == 0));
    }

    private static Scene WhereTwice()
    {
        int[] numbers = [8, 3, 12, 5, 20, 7];
        var t = new Trace("where-twice", "Два Where")
            .From("numbers")
            .Then("Where", "n => n > 4")
            .Then("Where", "n => n < 10");

        t.Start();
        t.Results(t.Source("numbers", numbers)
            .Where(t.Test<int>(0, n => n > 4, n => $"{n} > 4"))
            .Where(t.Test<int>(1, n => n < 10, n => $"{n} < 10")));
        t.Finish("Елемент проходить обидва фільтри по черзі — як одна умова з &&.");

        return t.Check(numbers.Where(n => n > 4).Where(n => n < 10));
    }

    private static Scene WhereIndex()
    {
        int[] numbers = [8, 3, 12, 5, 20, 7];
        var t = new Trace("where-index", "Where з індексом")
            .From("numbers")
            .Then("Where", "(n, index) => index % 2 == 0");

        t.Start();
        t.Results(t.Source("numbers", numbers).Where((n, index) =>
        {
            bool ok = index % 2 == 0;
            Token token = t.Find(n);
            token.Sub = $"index {index}";
            t.Judge(token, 0, $"{index} % 2 == 0", ok, ok);
            return ok;
        }));
        t.Finish("Умова дивиться на номер елемента, а не на значення.");

        return t.Check(numbers.Where((n, index) => index % 2 == 0));
    }

    private static readonly object?[] Mixed = [1, "два", 3.5, 4, null, "п'ять"];

    private static string Show(object? item) => item is string text ? $"\"{text}\"" : Trace.Text(item);

    private static Scene OfType()
    {
        var t = new Trace("oftype", "OfType").From("mixed").Then("OfType<int>");
        t.PullNote = token =>
        {
            bool ok = token.Value is int;
            token.State = ok ? "ok" : "no";
            return $"{token.Label} is int → {(ok ? "true" : "false: пропускаємо")}";
        };

        t.Start();
        t.Results(t.Source("mixed", Mixed, Show).OfType<int>());
        t.Finish("OfType мовчки пропускає інші типи та null.");

        return t.Check(Mixed.OfType<int>());
    }

    private static Scene Cast()
    {
        var t = new Trace("cast", "Cast").From("mixed").Then("Cast<int>");
        t.PullNote = token =>
        {
            bool ok = token.Value is int;
            token.State = ok ? "ok" : "no";
            return ok ? $"{token.Label} є int — проходить" : $"{token.Label} не є int — Cast кидає виняток";
        };

        t.Start();

        try
        {
            t.Results(t.Source("mixed", Mixed, Show).Cast<int>());
        }
        catch (InvalidCastException)
        {
            t.Finish("Cast вимагає, щоб кожен елемент був int. Решта не читається.", value: "InvalidCastException");
        }

        return t.Check("1 | InvalidCastException");
    }

    // ---- проєкція ------------------------------------------------------------

    private static readonly Pupil[] Three =
    [
        new("Олена", "КН-21", 91), new("Богдан", "КН-22", 68), new("Ірина", "КН-21", 84),
    ];

    private static Scene Select()
    {
        var t = new Trace("select", "Select").From("students").Then("Select", "s => s.Score");

        t.Start();
        t.Results(t.Source("students", Three, s => $"{s.Name} {s.Score}")
            .Select(t.Map<Pupil, int>(0, s => s.Score, s => $"{s.Name}.Score")));
        t.Finish("Select віддає стільки ж елементів, скільки отримав, але вже іншого типу.");

        return t.Check(Three.Select(s => s.Score));
    }

    private static Scene SelectIndex()
    {
        var t = new Trace("select-index", "Select з індексом")
            .From("students")
            .Then("Select", "(s, i) => $\"{i + 1}. {s.Name}\"");

        t.Start();
        t.Results(t.Source("students", Three, s => s.Name).Select((s, i) =>
        {
            string text = $"{i + 1}. {s.Name}";
            t.Change(t.Find(s), 0, text, text, $"({s.Name}, {i})");
            return text;
        }));
        t.Finish("Другий параметр лямбди — номер елемента, з нуля.");

        return t.Check(Three.Select((s, i) => $"{i + 1}. {s.Name}"));
    }

    private static readonly Team[] Teams =
    [
        new("КН-21", ["Олена", "Ірина"]), new("КН-22", ["Богдан", "Марко", "Софія"]), new("КН-23", []),
    ];

    private static IEnumerable<string> Flatten(Trace t, Team team)
    {
        foreach (string name in team.Students)
        {
            t.Spawn(name, name, "mem", "op0");
        }

        string note = team.Students.Count > 0
            ? $"{team.Name}: лямбда повертає список, SelectMany перебирає його"
            : $"{team.Name}: список порожній — у результат нічого не додається";
        string list = $"[{string.Join(", ", team.Students)}]";
        t.Add(note, 0, new CallInfo(0, $"{team.Name}.Students", list, null));

        return team.Students;
    }

    private static Scene SelectMany()
    {
        var t = new Trace("select-many", "SelectMany")
            .From("groups")
            .Then("SelectMany", "g => g.Students")
            .Memory("внутрішній список");
        t.UnclaimedIsRejected = false;

        t.Start();
        t.Results(t.Source("groups", Teams, g => $"{g.Name} [{g.Students.Count}]").SelectMany(g => Flatten(t, g)));
        t.Finish("Три списки злилися в один потік із п'яти імен.");

        return t.Check(Teams.SelectMany(g => g.Students));
    }

    private static Scene SelectManyResult()
    {
        var t = new Trace("select-many-result", "SelectMany з результатом")
            .From("groups")
            .Then("SelectMany", "g => g.Students, (g, name) => $\"{name} ({g.Name})\"", "g => g.Students, (g, name) => …")
            .Memory("внутрішній список");
        t.UnclaimedIsRejected = false;

        t.Start();
        t.Results(t.Source("groups", Teams, g => $"{g.Name} [{g.Students.Count}]").SelectMany(
            g => Flatten(t, g),
            (g, name) =>
            {
                string text = $"{name} ({g.Name})";
                t.Change(t.Find(name), 0, text, text, $"({g.Name}, {name})");
                return text;
            }));
        t.Finish("Друга функція бачить і зовнішній елемент (групу), і внутрішній (ім'я).");

        return t.Check(Teams.SelectMany(g => g.Students, (g, name) => $"{name} ({g.Name})"));
    }

    // ---- сортування ----------------------------------------------------------

    private static Trace Buffering<T>(Trace t, IEnumerable<T> sorted, string note)
    {
        t.PullTo = _ => "mem";
        t.PullNote = token => $"{t.OpName(0)} забирає в буфер: {token.Label}";
        t.BeforeFirstOut = () =>
        {
            t.Reorder(sorted);
            t.Add(note, 0);
        };

        return t;
    }

    private static Scene Order()
    {
        int[] numbers = [5, 1, 4, 2];
        var t = new Trace("order", "Order").From("numbers").Then("Order").Memory("буфер");
        Buffering(t, numbers.Order(), "Усе прочитано: буфер відсортовано за зростанням");

        t.Start();
        t.Results(t.Source("numbers", numbers).Order());
        t.Finish("Перший результат з'явився лише після читання всього джерела.");

        return t.Check(numbers.Order());
    }

    private static Scene OrderDescending()
    {
        int[] numbers = [5, 1, 4, 2];
        var t = new Trace("order-descending", "OrderDescending").From("numbers").Then("OrderDescending").Memory("буфер");
        Buffering(t, numbers.OrderDescending(), "Усе прочитано: буфер відсортовано за спаданням");

        t.Start();
        t.Results(t.Source("numbers", numbers).OrderDescending());
        t.Finish("Той самий буфер, зворотний порядок.");

        return t.Check(numbers.OrderDescending());
    }

    private static Scene Reverse()
    {
        int[] numbers = [5, 1, 4, 2];
        var t = new Trace("reverse", "Reverse").From("numbers").Then("Reverse").Memory("буфер");
        Buffering(t, numbers.AsEnumerable().Reverse(), "Усе прочитано: порядок перевернуто без порівнянь");

        t.Start();
        t.Results(t.Source("numbers", numbers).Reverse());
        t.Finish("Reverse не сортує: останній прочитаний віддається першим.");

        return t.Check(numbers.AsEnumerable().Reverse());
    }

    private static readonly Pupil[] Five =
    [
        new("Олена", "КН-21", 91), new("Богдан", "КН-22", 68), new("Ірина", "КН-21", 84),
        new("Марко", "КН-22", 91), new("Андрій", "КН-21", 68),
    ];

    private static string Scored(Pupil s) => $"{s.Name} {s.Score}";

    private static Scene OrderBy()
    {
        var t = new Trace("orderby", "OrderBy").From("students").Then("OrderBy", "s => s.Score").Memory("буфер");
        Buffering(t, Five.OrderBy(s => s.Score), "Відсортовано за ключем. Однакові ключі зберегли порядок джерела");

        t.Start();
        t.Results(t.Source("students", Five, Scored).OrderBy(s =>
        {
            Key(t, s, s.Score.ToString(), "s.Score", 0);
            return s.Score;
        }));
        t.Finish("Сортування стійке: Богдан лишився перед Андрієм, Олена — перед Марком.");

        return t.Check(Five.OrderBy(s => s.Score), Scored);
    }

    private static Scene OrderByDescending()
    {
        var t = new Trace("orderby-descending", "OrderByDescending")
            .From("students")
            .Then("OrderByDescending", "s => s.Score")
            .Memory("буфер");
        Buffering(t, Five.OrderByDescending(s => s.Score), "Відсортовано за ключем від більшого до меншого");

        t.Start();
        t.Results(t.Source("students", Five, Scored).OrderByDescending(s =>
        {
            Key(t, s, s.Score.ToString(), "s.Score", 0);
            return s.Score;
        }));
        t.Finish("Рівні за балом стоять так, як у джерелі.");

        return t.Check(Five.OrderByDescending(s => s.Score), Scored);
    }

    private static Scene ThenBy()
    {
        var t = new Trace("thenby", "ThenBy")
            .From("students")
            .Then("OrderByDescending", "s => s.Score")
            .Then("ThenBy", "s => s.Name")
            .Memory("буфер");
        var expected = Five.OrderByDescending(s => s.Score).ThenBy(s => s.Name);
        Buffering(t, expected, "Відсортовано за балом, а рівні за балом — за іменем");

        t.Start();
        t.Results(t.Source("students", Five, Scored)
            .OrderByDescending(s =>
            {
                Key(t, s, s.Score.ToString(), "s.Score", 0);
                return s.Score;
            })
            .ThenBy(s =>
            {
                Key(t, s, s.Name, "s.Name", 1);
                return s.Name;
            }));
        t.Finish("ThenBy працює лише всередині рівних за першим ключем.");

        return t.Check(expected, Scored);
    }

    private static Scene ThenByDescending()
    {
        var t = new Trace("thenby-descending", "ThenByDescending")
            .From("students")
            .Then("OrderBy", "s => s.Group")
            .Then("ThenByDescending", "s => s.Score")
            .Memory("буфер");
        var expected = Five.OrderBy(s => s.Group).ThenByDescending(s => s.Score);
        Buffering(t, expected, "Відсортовано за групою, а всередині групи — за балом від більшого");
        Func<Pupil, string> show = s => $"{s.Group} {s.Name} {s.Score}";

        t.Start();
        t.Results(t.Source("students", Five, show)
            .OrderBy(s =>
            {
                Key(t, s, s.Group, "s.Group", 0);
                return s.Group;
            })
            .ThenByDescending(s =>
            {
                Key(t, s, s.Score.ToString(), "s.Score", 1);
                return s.Score;
            }));
        t.Finish("Два ключі — одне сортування.");

        return t.Check(expected, show);
    }

    // ---- частини -------------------------------------------------------------

    private static readonly int[] Seven = [1, 2, 3, 4, 5, 6, 7];

    private static Trace Part(string id, string name, string method, string argument)
    {
        var t = new Trace(id, name).From("numbers").Then(method, argument);
        t.Start();
        return t;
    }

    private static Scene Take()
    {
        var t = Part("take", "Take", "Take", "3").Memory("лічильник");
        t.PullNote = token =>
        {
            t.SetChip($"взято {token.Index + 1} з 3");
            return $"Take читає {token.Label}";
        };

        t.Results(t.Source("numbers", Seven).Take(3));
        t.Finish("Набрано 3 — Take зупиняється. Числа 4–7 не читалися.");

        return t.Check(Seven.Take(3));
    }

    private static Scene Skip()
    {
        var t = Part("skip", "Skip", "Skip", "3").Memory("лічильник");
        t.PullNote = token =>
        {
            if (token.Index >= 3)
            {
                return $"Skip уже пропустив 3 — віддає {token.Label} далі";
            }

            token.State = "no";
            t.SetChip($"пропущено {token.Index + 1} з 3");
            return $"Skip пропускає {token.Label}";
        };

        t.Results(t.Source("numbers", Seven).Skip(3));
        t.Finish("Перші три пропущені, решта пройшла.");

        return t.Check(Seven.Skip(3));
    }

    private static Scene TakeLast()
    {
        var t = Part("take-last", "TakeLast", "TakeLast", "2").Memory("буфер на 2 елементи");
        t.PullTo = _ => "mem";
        t.PullNote = token =>
        {
            List<Token> buffer = t.InZone("mem");

            if (buffer.Count <= 2)
            {
                return $"TakeLast запам'ятовує {token.Label}";
            }

            t.Remove(buffer[0], "no");
            return $"Прийшло {token.Label} — {buffer[0].Label} уже не серед двох останніх";
        };
        t.BeforeFirstOut = () => t.Add("Джерело закінчилося: у буфері саме два останні", 0);

        t.Results(t.Source("numbers", Seven).TakeLast(2));
        t.Finish("Щоб знати, де кінець, довелося прочитати все.");

        return t.Check(Seven.TakeLast(2));
    }

    private static Scene SkipLast()
    {
        var t = Part("skip-last", "SkipLast", "SkipLast", "2").Memory("буфер на 2 елементи");
        t.PullTo = _ => "mem";
        t.PullNote = token => t.InZone("mem").Count > 2
            ? $"Прийшло {token.Label} — найстаріший у буфері вже точно не серед двох останніх"
            : $"SkipLast притримує {token.Label}: це може бути один із двох останніх";

        t.Results(t.Source("numbers", Seven).SkipLast(2));
        t.Finish("Два притримані виявилися останніми — вони в результат не йдуть.", clearMemory: true);

        return t.Check(Seven.SkipLast(2));
    }

    private static Scene TakeRange()
    {
        var t = Part("take-range", "Take(2..5)", "Take", "2..5").Memory("позиція");
        t.PullNote = token =>
        {
            t.SetChip($"індекс {token.Index}");

            if (token.Index >= 2)
            {
                return $"Індекс {token.Index} у межах 2..5 — {token.Label} проходить";
            }

            token.State = "no";
            return $"Індекс {token.Index} менший за 2 — {token.Label} пропускаємо";
        };

        t.Results(t.Source("numbers", Seven).Take(2..5));
        t.Finish("Права межа не входить: після індексу 4 читання припинено.");

        return t.Check(Seven.Take(2..5));
    }

    private static Scene TakeWhile()
    {
        var t = Part("take-while", "TakeWhile", "TakeWhile", "n => n != 4");

        t.Results(t.Source("numbers", Seven).TakeWhile(t.Test<int>(0, n => n != 4, n => $"{n} != 4")));
        t.Finish("Перше false — кінець: далі TakeWhile не читає, хоча 5, 6, 7 умові відповідають.");

        return t.Check(Seven.TakeWhile(n => n != 4));
    }

    private static Scene SkipWhile()
    {
        var t = Part("skip-while", "SkipWhile", "SkipWhile", "n => n != 4");
        bool open = false;
        t.PullNote = token => open ? $"Умову вже не перевіряють — {token.Label} проходить" : null;

        t.Results(t.Source("numbers", Seven).SkipWhile(n =>
        {
            bool skip = n != 4;
            open = !skip;
            t.Judge(t.Find(n), 0, $"{n} != 4", skip, !skip, skip ? $"{n} != 4 → true: пропускаємо" : $"{n} != 4 → false: звідси беремо все");
            return skip;
        }));
        t.Finish("Умова перевірялась лише до першого false.");

        return t.Check(Seven.SkipWhile(n => n != 4));
    }

    private static Scene Chunk()
    {
        var t = Part("chunk", "Chunk", "Chunk", "3").Memory("поточний пакет").Output("пакети");
        t.PullTo = _ => "mem";
        t.PullNote = token => $"Chunk кладе {token.Label} у пакет";
        int number = 0;

        foreach (int[] chunk in t.Source("numbers", Seven).Chunk(3))
        {
            string row = $"пакет {++number}";
            t.OutRow(row);

            foreach (int item in chunk)
            {
                t.Move(t.Find(item), "out", row, "ok");
            }

            t.Scene.Results.Add($"[{string.Join(" ", chunk)}]");
            string reason = chunk.Length == 3 ? "набрано 3" : "джерело закінчилося, пакет коротший";
            t.Add($"Пакет {number}: {reason}", 0, row: row);
        }

        t.Finish("Кожен пакет — окремий масив.");

        return t.Check(Seven.Chunk(3), chunk => $"[{string.Join(" ", chunk)}]");
    }

    private static Scene Page()
    {
        var t = new Trace("page", "Сторінка: Skip + Take")
            .From("numbers")
            .Then("Skip", "(page - 1) * size")
            .Then("Take", "size")
            .Memory("page = 2, size = 3");
        t.PullNote = token =>
        {
            if (token.Index >= 3)
            {
                return $"Skip віддає {token.Label} далі";
            }

            token.State = "no";
            return $"Skip пропускає {token.Label}: це перша сторінка";
        };

        t.Start();
        int taken = 0;

        foreach (int item in t.Source("numbers", Seven).Skip(3).Take(3))
        {
            t.Move(t.Find(item), "op1", state: "ok");
            t.SetChip($"на сторінці {++taken} з 3");
            t.Add($"Take бере {item}", 1);
            t.Emit(item, op: 1);
        }

        t.Finish("Друга сторінка готова; число 7 навіть не читалося.");

        return t.Check(Seven.Skip(3).Take(3));
    }

    // ---- окремі елементи -----------------------------------------------------

    private static readonly int[] Four = [10, 25, 40, 55];

    private static Trace Element(string id, string name, string method, string argument = "")
    {
        var t = new Trace(id, name).From("numbers").Then(method, argument).Output("значення");
        t.Start("Негайний оператор: виклик одразу починає перебір.");
        return t;
    }

    private static Scene First()
    {
        var t = Element("first", "First", "First");
        int result = t.Source("numbers", Four).First();
        t.Emit(result, $"Перший же елемент і є відповіддю: {result}");
        t.Finish("Решта не читається.");

        return t.Check("10");
    }

    private static Scene FirstWhere()
    {
        var t = Element("first-where", "First(умова)", "First", "n => n > 20");
        int result = t.Source("numbers", Four).First(t.Test<int>(0, n => n > 20, n => $"{n} > 20"));
        t.Emit(result, $"Перший збіг — {result}");
        t.Finish("First зупиняється на першому збігу.");

        return t.Check(Four.First(n => n > 20).ToString());
    }

    private static Scene FirstOrDefault()
    {
        var t = Element("first-or-default", "FirstOrDefault", "FirstOrDefault", "n => n > 100");
        int result = t.Source("numbers", Four).FirstOrDefault(t.Test<int>(0, n => n > 100, n => $"{n} > 100"));
        t.Finish("Збігів немає: повертається default(int). First тут кинув би виняток.", value: result.ToString());

        return t.Check("0");
    }

    // предикат, який тримає збіг у пам'яті, доки не стане ясно, що він відповідь
    private static Func<int, bool> Holding(Trace t, Func<int, bool> predicate, Func<int, string> text, bool replace) =>
        n =>
        {
            bool ok = predicate(n);
            Token token = t.Find(n);
            bool second = ok && !replace && t.InZone("mem").Count > 0;

            if (ok && !second)
            {
                foreach (Token old in t.InZone("mem"))
                {
                    t.Remove(old, "used");
                }

                t.Move(token, "mem");
            }

            string? note = second ? $"{text(n)} → true: це вже другий збіг" : null;
            t.Judge(token, 0, text(n), ok, ok && !second, note);
            return ok;
        };

    private static Scene Last()
    {
        var t = Element("last", "Last(умова)", "Last", "n => n < 40").Memory("останній збіг");
        int result = t.Source("numbers", Four).Last(Holding(t, n => n < 40, n => $"{n} < 40", replace: true));
        t.Emit(result, $"Джерело закінчилося: останній збіг — {result}");
        t.Finish("Показано послідовність без індексів. Масив чи список Last переглядає з кінця.");

        return t.Check(Four.Last(n => n < 40).ToString());
    }

    private static Scene Single()
    {
        var t = Element("single", "Single", "Single", "n => n % 10 == 5 && n < 40").Memory("знайдений елемент");
        int result = t.Source("numbers", Four)
            .Single(Holding(t, n => n % 10 == 5 && n < 40, n => $"{n} % 10 == 5 && {n} < 40", replace: false));
        t.Emit(result, $"Другого збігу немає — відповідь {result}");
        t.Finish("Single читає все: інакше не довести, що такий елемент один.");

        return t.Check(Four.Single(n => n % 10 == 5 && n < 40).ToString());
    }

    private static Scene SingleOrDefault()
    {
        var t = Element("single-or-default", "SingleOrDefault", "SingleOrDefault", "n => n > 20").Memory("знайдений елемент");

        try
        {
            t.Source("numbers", Four).SingleOrDefault(Holding(t, n => n > 20, n => $"{n} > 20", replace: false));
        }
        catch (InvalidOperationException)
        {
            t.Finish("Два збіги — помилка навіть для OrDefault: default лише коли збігів нуль.",
                clearMemory: true, value: "InvalidOperationException");
        }

        return t.Check("InvalidOperationException");
    }

    private static Scene ElementAt()
    {
        var t = Element("element-at", "ElementAt", "ElementAt", "2").Memory("позиція");
        t.PullNote = token =>
        {
            t.SetChip($"індекс {token.Index}");
            return $"ElementAt читає {token.Label}: індекс {token.Index}, потрібен 2";
        };

        int result = t.Source("numbers", Four).ElementAt(2);
        t.Emit(result, $"Індекс 2 — це {result}");
        t.Finish("ElementAt(^1) рахував би з кінця.");

        return t.Check("40");
    }

    private static Scene Index()
    {
        string[] names = ["Олена", "Богдан", "Ірина"];
        var t = new Trace("index", "Index").From("names").Then("Index");
        t.Start();

        foreach (var (index, name) in t.Source("names", names).Index())
        {
            string text = $"({index}, {name})";
            t.Change(t.Find(name), 0, (index, name), text, name);
            t.Emit((index, name));
        }

        t.Finish("Index віддає пари «номер — елемент»: окремий лічильник не потрібен.");

        return t.Check(names.Index(), pair => $"({pair.Index}, {pair.Item})");
    }

    // ---- перевірки та підсумки -----------------------------------------------

    private static readonly int[] Scores = [91, 68, 84, 59];

    private static Trace Check(string id, string name, string method, string argument = "")
    {
        var t = new Trace(id, name).From("scores").Then(method, argument).Output("значення");
        t.UnclaimedIsRejected = false;
        t.Start("Негайний оператор: виклик одразу починає перебір.");
        return t;
    }

    private static Scene Any()
    {
        var t = Check("any", "Any", "Any", "s => s < 70");
        bool result = t.Source("scores", Scores).Any(t.Test<int>(0, s => s < 70, s => $"{s} < 70"));
        t.Finish("Знайшовся хоча б один — Any зупиняється.", value: Trace.Text(result));

        return t.Check(Trace.Text(Scores.Any(s => s < 70)));
    }

    private static Scene All()
    {
        var t = Check("all", "All", "All", "s => s >= 70");
        bool result = t.Source("scores", Scores).All(t.Test<int>(0, s => s >= 70, s => $"{s} >= 70"));
        t.Finish("Перше порушення — і відповідь відома. Для порожньої послідовності All дає True.", value: Trace.Text(result));

        return t.Check(Trace.Text(Scores.All(s => s >= 70)));
    }

    private static Scene Contains()
    {
        var t = Check("contains", "Contains", "Contains", "84");
        t.PullNote = token =>
        {
            bool same = token.Value is 84;
            token.State = same ? "ok" : "no";
            return $"{token.Label} == 84 → {(same ? "true" : "false")}";
        };

        bool result = t.Source("scores", Scores).Contains(84);
        t.Finish("Значення знайдено — далі не читається.", value: Trace.Text(result));

        return t.Check("True");
    }

    private static Scene Count()
    {
        var t = Check("count", "Count", "Count", "s => s >= 75").Memory("лічильник");
        int counter = 0;
        t.SetChip("0");

        int result = t.Source("scores", Scores).Count(s =>
        {
            bool ok = s >= 75;

            if (ok)
            {
                t.SetChip((++counter).ToString());
            }

            t.Judge(t.Find(s), 0, $"{s} >= 75", ok, ok);
            return ok;
        });
        t.Finish("Count перевіряє всі елементи.", value: result.ToString());

        return t.Check(Scores.Count(s => s >= 75).ToString());
    }

    private static Scene Running(string id, string name, string method, string title, Func<IEnumerable<int>, string> run, Func<int, int, (string Chip, string Note)> step, string expected)
    {
        var t = Check(id, name, method).Memory(title);
        t.PullNote = token =>
        {
            var (chip, note) = step((int)token.Value!, token.Index);
            t.SetChip(chip);
            return note;
        };

        string result = run(t.Source("scores", Scores));
        t.Finish($"Читається все джерело; відповідь — {result}.", value: result);

        return t.Check(expected);
    }

    private static Scene Sum()
    {
        int sum = 0;
        return Running("sum", "Sum", "Sum", "накопичена сума", s => s.Sum().ToString(),
            (value, _) =>
            {
                int before = sum;
                sum += value;
                return (sum.ToString(), $"{before} + {value} = {sum}");
            },
            Scores.Sum().ToString());
    }

    private static Scene Min()
    {
        int best = int.MaxValue;
        return Running("min", "Min", "Min", "найменше досі", s => s.Min().ToString(),
            (value, _) =>
            {
                bool better = value < best;
                best = Math.Min(best, value);
                return (best.ToString(), better ? $"{value} — новий мінімум" : $"{value} не менше за {best}");
            },
            Scores.Min().ToString());
    }

    private static Scene Max()
    {
        int best = int.MinValue;
        return Running("max", "Max", "Max", "найбільше досі", s => s.Max().ToString(),
            (value, _) =>
            {
                bool better = value > best;
                best = Math.Max(best, value);
                return (best.ToString(), better ? $"{value} — новий максимум" : $"{value} не більше за {best}");
            },
            Scores.Max().ToString());
    }

    private static Scene Average()
    {
        int sum = 0;
        return Running("average", "Average", "Average", "сума та кількість", s => Trace.Text(s.Average()),
            (value, index) =>
            {
                sum += value;
                return ($"{sum} / {index + 1}", $"Average додає {value}: сума {sum}, кількість {index + 1}");
            },
            Trace.Text(Scores.Average()));
    }

    // ---- виконання запиту ----------------------------------------------------

    private static Scene Deferred()
    {
        int[] numbers = [4, 9, 2, 7, 5];
        var t = new Trace("deferred", "Where → Select → Take")
            .From("numbers")
            .Then("Where", "n => n > 3")
            .Then("Select", "n => n * 10")
            .Then("Take", "2")
            .Memory("лічильник Take");

        var query = t.Source("numbers", numbers)
            .Where(t.Test<int>(0, n => n > 3, n => $"{n} > 3"))
            .Select(t.Map<int, int>(1, n => n * 10, n => $"{n} * 10"))
            .Take(2);

        t.Start("Запит створено: жодна лямбда ще не викликалась.");
        int taken = 0;

        foreach (int item in query)
        {
            t.Move(t.Find(item), "op2", state: "ok");
            t.SetChip($"{++taken} з 2");
            t.Add($"Take віддає {item} далі: це {taken}-й із двох", 2);
            t.Emit(item, op: 2);
        }

        t.Finish("Take набрав 2. Числа 2, 7, 5 не читалися, лямбди для них не викликались.");

        return t.Check(numbers.Where(n => n > 3).Select(n => n * 10).Take(2));
    }

    private static Scene Buffered()
    {
        int[] numbers = [4, 9, 2, 7, 5];
        var t = new Trace("buffered", "Where → Order → Take")
            .From("numbers")
            .Then("Where", "n => n > 3")
            .Then("Order")
            .Then("Take", "2")
            .Memory("буфер Order");

        var query = t.Source("numbers", numbers)
            .Where(n =>
            {
                bool ok = n > 3;
                Token token = t.Find(n);
                t.Judge(token, 0, $"{n} > 3", ok, ok);

                if (ok)
                {
                    t.Move(token, "mem", state: "ok");
                    t.Add($"{n} іде в буфер Order", 1);
                }

                return ok;
            })
            .Order()
            .Take(2);

        t.BeforeFirstOut = () =>
        {
            t.Reorder(numbers.Where(n => n > 3).Order());
            t.Add("Щоб назвати найменше, Order мусив прочитати все", 1);
        };

        t.Start("Запит створено: жодна лямбда ще не викликалась.");

        foreach (int item in query)
        {
            t.BeforeOut();
            t.Move(t.Find(item), "op2", state: "ok");
            t.Add($"Take бере {item}", 2);
            t.Emit(item, op: 2);
        }

        t.Finish("Той самий Take(2), але перед сортуванням ліниве читання не рятує.", clearMemory: true);

        return t.Check(numbers.Where(n => n > 3).Order().Take(2));
    }

    private static readonly string[] Drinks = ["кава", "чай", "кава", "сік"];

    private static Scene ToList()
    {
        var t = new Trace("to-list", "ToList")
            .From("words")
            .Then("Where", "w => w.Length > 3")
            .Then("ToList")
            .Output("List<string>");

        t.Start("ToList — негайний оператор: запит виконується в момент виклику.");
        t.Source("words", Drinks)
            .Where(t.Test<string>(0, w => w.Length > 3, w => $"{w.Length} > 3"))
            .Select(w =>
            {
                t.Emit(w, $"ToList додає «{w}» у список", 1);
                return w;
            })
            .ToList();
        t.Finish("Результат збережено: повторний перебір списку лямбду не викличе.");

        return t.Check(Drinks.Where(w => w.Length > 3).ToList());
    }

    private static Scene ToArray()
    {
        var t = new Trace("to-array", "ToArray").From("words").Then("Order").Then("ToArray").Memory("буфер Order").Output("string[]");
        Buffering(t, Drinks.Order(), "Буфер відсортовано за абеткою");

        t.Start("ToArray — негайний оператор: запит виконується в момент виклику.");

        foreach (string word in t.Source("words", Drinks).Order().ToArray())
        {
            t.Emit(word, $"«{word}» — у масиві", 1);
        }

        t.Finish("Масив має фіксовану довжину й доступ за індексом.");

        return t.Check(Drinks.Order().ToArray());
    }

    private static Scene ToHashSet()
    {
        var t = new Trace("to-hashset", "ToHashSet").From("words").Then("ToHashSet").Output("HashSet<string>");

        t.Start("ToHashSet — негайний оператор: запит виконується в момент виклику.");
        t.Source("words", Drinks)
            .Select(w =>
            {
                if (t.InZone("out").Any(token => token.Label == w))
                {
                    t.Find(w).State = "no";
                    t.Add($"«{w}» уже є — множина не тримає повторів", 0);
                }
                else
                {
                    t.Emit(w, $"«{w}» додано в множину");
                }

                return w;
            })
            .ToHashSet();
        t.Finish("Чотири слова на вході, три різні в множині.");

        return t.Check(Drinks.ToHashSet());
    }

    private static Scene ToDictionary()
    {
        var t = new Trace("to-dictionary", "ToDictionary")
            .From("words")
            .Then("Distinct")
            .Then("ToDictionary", "w => w, w => w.Length")
            .Output("Dictionary<string, int>");
        t.PullNote = token =>
        {
            if (!t.InZone("out").Any(other => Equals(other.Value, token.Value)))
            {
                return $"Distinct читає {token.Label}";
            }

            token.State = "no";
            return $"«{token.Label}» уже був — Distinct його відкидає";
        };

        t.Start("ToDictionary — негайний оператор: запит виконується в момент виклику.");
        t.Source("words", Drinks)
            .Distinct()
            .ToDictionary(
                w => w,
                w =>
                {
                    Token token = t.Find(w);
                    t.Change(token, 1, w, $"{w} → {w.Length}", $"ключ «{w}», значення {w}.Length");
                    t.Emit(w, $"Запис «{w}» → {w.Length} додано в словник", 1);
                    return w.Length;
                });
        t.Finish("Перша лямбда дає ключ, друга — значення.");

        return t.Check(Drinks.Distinct(), w => $"{w} → {w.Length}");
    }

    private static Scene ToDictionaryFail()
    {
        var t = new Trace("to-dictionary-fail", "Повтор ключа")
            .From("words")
            .Then("ToDictionary", "w => w")
            .Output("Dictionary<string, string>");
        t.Start("ToDictionary — негайний оператор: запит виконується в момент виклику.");

        try
        {
            t.Source("words", Drinks).ToDictionary(w =>
            {
                if (t.InZone("out").Any(token => token.Label == w))
                {
                    t.Find(w).State = "no";
                    t.Add($"Ключ «{w}» уже є в словнику", 0);
                }
                else
                {
                    t.Emit(w, $"Ключ «{w}» додано");
                }

                return w;
            });
        }
        catch (ArgumentException)
        {
            t.Finish("Ключі словника унікальні. Для кількох елементів на ключ потрібне групування.", value: "ArgumentException");
        }

        return t.Check("кава | чай | ArgumentException");
    }

    // ---- послідовності без колекції ------------------------------------------

    private static Scene Generator(string id, string name, string method, string argument, IEnumerable<int> items, string note)
    {
        var t = new Trace(id, name);
        t.Static(method, argument);
        t.Start("Послідовність описано, але жодного значення ще не створено.");
        t.Results(t.Generated(items));
        t.Finish(note);

        return t.Check(items);
    }

    private static Scene Range() =>
        Generator("range", "Range", "Range", "1, 5", Enumerable.Range(1, 5), "Другий аргумент — кількість, а не остання межа.");

    private static Scene Repeat()
    {
        var t = new Trace("repeat", "Repeat");
        t.Static("Repeat", "\"ха\", 3");
        t.Start("Послідовність описано, але жодного значення ще не створено.");
        t.Results(t.Generated(Enumerable.Repeat("ха", 3)));
        t.Finish("Одне й те саме значення задану кількість разів.");

        return t.Check(Enumerable.Repeat("ха", 3));
    }

    private static Scene Empty()
    {
        var t = new Trace("empty", "Empty");
        t.Static("Empty<int>", "");
        t.Output("значення");
        t.Start("Послідовність без жодного елемента.");
        int count = Enumerable.Empty<int>().Count();
        t.Finish("foreach по ній не виконає жодної ітерації. Зручно повертати замість null.", value: $"Count() = {count}");

        return t.Check("Count() = 0");
    }

    private static Scene Sequence() =>
        Generator("sequence", "Sequence", "Sequence", "0, 20, 5", Enumerable.Sequence(0, 20, 5), "Початок, кінець включно та крок.");

    private static Scene InfiniteSequence()
    {
        var t = new Trace("infinite-sequence", "InfiniteSequence");
        t.Static("InfiniteSequence", "1, 3");
        t.Then("Take", "4").Memory("лічильник Take");
        t.Start("Кінця в послідовності немає, тому її обмежують.");
        int taken = 0;

        foreach (int item in t.Generated(Enumerable.InfiniteSequence(1, 3)).Take(4))
        {
            t.Move(t.Find(item), "op1", state: "ok");
            t.SetChip($"{++taken} з 4");
            t.Add($"Take віддає {item} далі", 1);
            t.Emit(item, op: 1);
        }

        t.Finish("Take(4) зупинив генератор: наступне значення не обчислювалось.");

        return t.Check(Enumerable.InfiniteSequence(1, 3).Take(4));
    }
}
