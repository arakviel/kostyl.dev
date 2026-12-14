// Сцени для лекції «LINQ: групування, з'єднання, множини»
namespace LinqViz;

record Member(string Name, string Group);

record Curator(string Code, string Name);

record Purchase(string Client, decimal Total);

record Student(int Id, string Name);

class Point(int x, int y)
{
    public int X { get; } = x;

    public int Y { get; } = y;
}

public static partial class Catalog
{
    public static SceneSet[] Grouping() =>
    [
        new("grouping", "Групування", GroupBy, GroupBySummary, ToLookup, CountBy, AggregateBy),
        new("joins", "З'єднання", Join, GroupJoin, LeftJoin, RightJoin),
        new("aggregation", "Агрегація", MaxBy, MinBy, AggregateSeed, AggregateNoSeed, AggregateResult),
        new("sets", "Множини", Distinct, Union, Intersect, Except, Concat, SequenceEqual),
        new("sets-by", "Операції за ключем", DistinctBy, UnionBy, IntersectBy, ExceptBy),
        new("zip", "Zip та краї послідовності", Zip, Prepend, Append, DefaultIfEmptyNone, DefaultIfEmptySome),
    ];

    // ---- групування ----------------------------------------------------------

    private static readonly Pupil[] Class =
    [
        new("Олена", "КН-21", 91), new("Богдан", "КН-22", 68), new("Ірина", "КН-21", 84),
        new("Марко", "КН-22", 77), new("Софія", "КН-21", 59),
    ];

    private static Func<T, TKey> Bucket<T, TKey>(Trace t, Func<T, TKey> selector, Func<T, string> expression)
        where TKey : notnull =>
        item =>
        {
            TKey key = selector(item);
            string row = Trace.Text(key);
            Token token = t.Find(item);
            t.MemRow(row);
            t.Move(token, "mem", row);
            t.Highlight(token);
            t.Add($"Ключ «{row}»: {token.Label} іде в цю групу", 0, new CallInfo(0, expression(item), row, null), row: row);
            return key;
        };

    private static Scene GroupBy()
    {
        var t = new Trace("group-by", "GroupBy")
            .From("students")
            .Then("GroupBy", "s => s.Group")
            .Memory("групи за ключем")
            .Output("групи");
        Func<Pupil, string> show = s => $"{s.Name} {s.Group}";

        t.Start();
        bool first = true;

        foreach (IGrouping<string, Pupil> group in t.Source("students", Class, show)
                     .GroupBy(Bucket<Pupil, string>(t, s => s.Group, s => $"{s.Name}.Group")))
        {
            if (first)
            {
                t.Add("Джерело прочитано повністю — лише тепер GroupBy віддає першу групу", 0);
                first = false;
            }

            t.OutRow(group.Key);

            foreach (Pupil student in group)
            {
                t.Move(t.Find(student), "out", group.Key, "ok");
            }

            t.Scene.Results.Add($"{group.Key}: {string.Join(", ", group.Select(s => s.Name))}");
            t.Add($"Група з ключем «{group.Key}»", 0, row: group.Key);
        }

        t.Finish("Групи — у порядку першої появи ключа, елементи в групі — як у джерелі.");

        return t.Check(Class.GroupBy(s => s.Group), g => $"{g.Key}: {string.Join(", ", g.Select(s => s.Name))}");
    }

    private static string Summary(IGrouping<string, Pupil> g) => $"{g.Key}: {g.Count()}, середній {g.Average(s => s.Score):F1}";

    private static Scene GroupBySummary()
    {
        var t = new Trace("group-summary", "GroupBy + Select")
            .From("students")
            .Then("GroupBy", "s => s.Group")
            .Then("Select", "g => $\"{g.Key}: {g.Count()}, середній {g.Average(s => s.Score):F1}\"", "g => рядок звіту")
            .Memory("групи за ключем");

        t.Start();

        var report = t.Source("students", Class, s => $"{s.Name} {s.Group} {s.Score}")
            .GroupBy(Bucket<Pupil, string>(t, s => s.Group, s => $"{s.Name}.Group"))
            .Select(g =>
            {
                foreach (Pupil student in g)
                {
                    t.Remove(t.Find(student), "ok");
                }

                string row = Summary(g);
                t.Produce(row, row, $"Група {g.Key} згорнута в один рядок звіту", 1);
                return row;
            })
            .ToList();

        t.Finish("З кожної групи вийшло рівно одне значення.");

        return t.Check(Class.GroupBy(s => s.Group).Select(Summary));
    }

    private static Scene ToLookup()
    {
        string[] words = ["кит", "кіт", "лис", "рак", "лев"];
        var t = new Trace("to-lookup", "ToLookup")
            .From("words")
            .Then("ToLookup", "w => w[0]")
            .Memory("lookup");

        t.Start("ToLookup — негайний: читає все джерело в момент виклику.");
        ILookup<char, string> lookup = t.Source("words", words).ToLookup(Bucket<string, char>(t, w => w[0], w => $"\"{w}\"[0]"));
        t.Release();

        foreach (char key in new[] { 'к', 'я' })
        {
            string found = lookup[key].Any() ? string.Join(", ", lookup[key]) : "порожня група";
            t.Scene.Results.Add(found);
            string note = lookup[key].Any()
                ? $"lookup['{key}'] → {found}: доступ за ключем без перебору"
                : $"lookup['{key}'] → порожня група, а не виняток";
            t.Add(note, -1, row: key.ToString());
        }

        t.Add("words.Add(\"рись\") тепер нічого тут не змінить: lookup уже побудований. GroupBy побачив би нове слово.", -1);

        return t.Check("кит, кіт | порожня група");
    }

    private static Scene CountBy()
    {
        string[] words = ["мама", "мила", "раму", "а", "рама", "мила", "маму", "мила"];
        var t = new Trace("count-by", "CountBy").From("words").Then("CountBy", "w => w").Memory("лічильник на ключ");
        t.UnclaimedIsRejected = false;
        var counts = new Dictionary<string, int>();

        t.Start();
        var query = t.Source("words", words).CountBy(w =>
        {
            counts[w] = counts.GetValueOrDefault(w) + 1;
            t.SetChip($"{w}: {counts[w]}", w);
            t.Add($"«{w}»: тепер {counts[w]}. Саме слово далі не зберігається", 0, new CallInfo(0, $"ключ {w}", w, null));
            return w;
        });

        foreach (var (word, count) in query)
        {
            string pair = $"{word}: {count}";
            t.DropChip(pair);
            t.Produce(pair, pair, $"Пара «{word} — {count}»");
        }

        t.Finish("Груп із елементами не було — лише число на кожен ключ.");

        return t.Check(words.CountBy(w => w), p => $"{p.Key}: {p.Value}");
    }

    private static Scene AggregateBy()
    {
        Purchase[] orders = [new("Олена", 250m), new("Марко", 900m), new("Олена", 120m)];
        var t = new Trace("aggregate-by", "AggregateBy")
            .From("orders")
            .Then("AggregateBy", "o => o.Client, 0m, (sum, o) => sum + o.Total", "o => o.Client, 0m, …")
            .Memory("накопичувач на ключ");
        t.UnclaimedIsRejected = false;

        t.Start();
        var query = t.Source("orders", orders, o => $"{o.Client} {o.Total}").AggregateBy(
            o => o.Client,
            0m,
            (sum, o) =>
            {
                decimal next = sum + o.Total;
                t.SetChip($"{o.Client}: {next}", o.Client);
                t.Add($"{o.Client}: {sum} + {o.Total} = {next}", 0, new CallInfo(0, $"{sum} + {o.Total}", Trace.Text(next), null));
                return next;
            });

        foreach (var (client, total) in query)
        {
            string pair = $"{client}: {total}";
            t.DropChip(pair);
            t.Produce(pair, pair, $"Підсумок клієнта {client}");
        }

        t.Finish("На кожен ключ — свій накопичувач, початкове значення 0m.");

        return t.Check(orders.AggregateBy(o => o.Client, 0m, (sum, o) => sum + o.Total), p => $"{p.Key}: {p.Value}");
    }

    // ---- з'єднання -----------------------------------------------------------

    private static readonly Member[] Members =
    [
        new("Олена", "КН-21"), new("Богдан", "КН-22"), new("Ірина", "КН-21"), new("Юрій", "КН-24"),
    ];

    private static readonly Curator[] Curators =
    [
        new("КН-21", "Петренко"), new("КН-22", "Коваль"), new("КН-23", "Мельник"),
    ];

    private static Trace Joining(string id, string name, string method, string outer, string memory)
    {
        string result = method switch
        {
            "RightJoin" => "(s, g) => $\"{g.Code} — {s?.Name ?? \"нікого\"}\"",
            "LeftJoin" => "(s, g) => $\"{s.Name} — {g?.Curator ?? \"без куратора\"}\"",
            _ => "(s, g) => $\"{s.Name} — {g.Curator}\"",
        };
        var t = new Trace(id, name)
            .From(outer)
            .Then(method, $"groups,\n        s => s.Group,\n        g => g.Code,\n        {result}", "s.Group == g.Code")
            .Memory(memory);
        t.PullNote = token => token.Zone == "mem" && token.Index == 0
            ? $"Щоб не перебирати колекцію для кожної пари, {method} один раз складає з неї lookup: {token.Label}"
            : null;
        t.Start();
        return t;
    }

    // ключ боку, який складається в lookup
    private static void Store<T>(Trace t, T item, string key)
    {
        Token token = t.Find(item);
        t.MemRow(key);
        t.Move(token, "mem", key);
        t.Highlight(token);
        t.Add($"{token.Label} лягає в lookup під ключем {key}", 0, row: key);
    }

    private static void Seek<T>(Trace t, T item, string key, bool found, string miss, bool drops = false)
    {
        Token token = t.Find(item);
        t.Highlight(token);

        if (!found && drops)
        {
            token.State = "no";
        }

        if (found)
        {
            t.MemRow(key);
        }

        string note = found ? $"{token.Label}: беремо з lookup усе під ключем {key}" : $"Ключа {key} в lookup немає — {miss}";
        t.Add(note, 0, new CallInfo(0, $"ключ {key}", found ? "є" : "немає", found), row: found ? key : null);
    }

    private static Scene Join()
    {
        var t = Joining("join", "Join", "Join", "students", "lookup із groups");
        t.PullTo = src => src == 0 ? "op0" : "mem";

        t.Source("students", Members, s => $"{s.Name} {s.Group}").Join(
                t.Source("groups", Curators, g => $"{g.Code} {g.Name}"),
                s =>
                {
                    Seek(t, s, s.Group, Curators.Any(g => g.Code == s.Group), "пари не буде", drops: true);
                    return s.Group;
                },
                g =>
                {
                    Store(t, g, g.Code);
                    return g.Code;
                },
                (s, g) =>
                {
                    string pair = $"{s.Name} — {g.Name}";
                    t.Find(s).State = "ok";
                    t.Produce(pair, pair, $"Пара: {pair}");
                    return pair;
                })
            .ToList();

        t.Finish("Внутрішнє з'єднання: Юрій і КН-23 без пари в результат не потрапили.");

        return t.Check(Members.Join(Curators, s => s.Group, g => g.Code, (s, g) => $"{s.Name} — {g.Name}"));
    }

    private static Scene LeftJoin()
    {
        var t = Joining("left-join", "LeftJoin", "LeftJoin", "students", "lookup із groups");
        t.PullTo = src => src == 0 ? "op0" : "mem";
        Func<Member, Curator?, string> pairing = (s, g) => $"{s.Name} — {g?.Name ?? "без куратора"}";

        t.Source("students", Members, s => $"{s.Name} {s.Group}").LeftJoin(
                t.Source("groups", Curators, g => $"{g.Code} {g.Name}"),
                s =>
                {
                    Seek(t, s, s.Group, Curators.Any(g => g.Code == s.Group), "але лівий елемент лишається");
                    return s.Group;
                },
                g =>
                {
                    Store(t, g, g.Code);
                    return g.Code;
                },
                (s, g) =>
                {
                    string pair = pairing(s, g);
                    t.Find(s).State = "ok";
                    t.Produce(pair, pair, g is null ? $"Замість пари — null: {pair}" : $"Пара: {pair}");
                    return pair;
                })
            .ToList();

        t.Finish("Кожен лівий елемент є в результаті хоча б раз.");

        return t.Check(Members.LeftJoin(Curators, s => s.Group, g => g.Code, pairing));
    }

    private static Scene RightJoin()
    {
        var t = Joining("right-join", "RightJoin", "RightJoin", "students", "lookup зі students");
        t.PullTo = src => src == 1 ? "op0" : "mem";
        Func<Member?, Curator, string> pairing = (s, g) => $"{g.Code} — {s?.Name ?? "нікого"}";

        t.Source("students", Members, s => $"{s.Name} {s.Group}").RightJoin(
                t.Source("groups", Curators, g => $"{g.Code} {g.Name}"),
                s =>
                {
                    Store(t, s, s.Group);
                    return s.Group;
                },
                g =>
                {
                    Seek(t, g, g.Code, Members.Any(s => s.Group == g.Code), "але правий елемент лишається");
                    return g.Code;
                },
                (s, g) =>
                {
                    string pair = pairing(s, g);
                    t.Find(g).State = "ok";
                    t.Produce(pair, pair, s is null ? $"Замість студента — null: {pair}" : $"Пара: {pair}");
                    return pair;
                })
            .ToList();

        t.Finish("Зберігаються всі праві (groups). Юрій із КН-24 без пари не потрапив.");

        return t.Check(Members.RightJoin(Curators, s => s.Group, g => g.Code, pairing));
    }

    private static Scene GroupJoin()
    {
        var t = new Trace("group-join", "GroupJoin")
            .From("groups")
            .Then("GroupJoin", "students,\n        g => g.Code,\n        s => s.Group,\n        (g, members) => $\"{g.Code}: {string.Join(\", \", members.Select(s => s.Name))}\"", "g.Code == s.Group")
            .Memory("lookup зі students");
        t.PullTo = src => src == 0 ? "op0" : "mem";
        Func<Curator, IEnumerable<Member>, string> roster = (g, members) =>
            members.Any() ? $"{g.Code}: {string.Join(", ", members.Select(s => s.Name))}" : $"{g.Code}: нікого";

        t.Start();
        t.Source("groups", Curators, g => $"{g.Code} {g.Name}").GroupJoin(
                t.Source("students", Members, s => $"{s.Name} {s.Group}"),
                g =>
                {
                    Seek(t, g, g.Code, Members.Any(s => s.Group == g.Code), "список буде порожнім");
                    return g.Code;
                },
                s =>
                {
                    Store(t, s, s.Group);
                    return s.Group;
                },
                (g, members) =>
                {
                    string row = roster(g, members);
                    t.Find(g).State = "ok";
                    t.Produce(row, row, $"Один результат на групу {g.Code}, зі списком");
                    return row;
                })
            .ToList();

        t.Finish("Результатів стільки ж, скільки елементів першої колекції — навіть з порожнім списком.");

        return t.Check(Curators.GroupJoin(Members, g => g.Code, s => s.Group, roster));
    }

    // ---- агрегація -----------------------------------------------------------

    private static Scene Extreme(string id, string name, Func<int, int, bool> better, string word)
    {
        Pupil[] students = [new("Олена", "КН-21", 91), new("Богдан", "КН-22", 68), new("Ірина", "КН-21", 84)];
        var t = new Trace(id, name).From("students").Then(name, "s => s.Score").Memory($"{word} досі").Output("значення");
        Pupil? best = null;

        t.Start("Негайний оператор: виклик одразу починає перебір.");
        Func<Pupil, int> key = s =>
        {
            Token token = t.Find(s);
            bool wins = best is null || better(s.Score, best.Score);

            if (wins)
            {
                foreach (Token old in t.InZone("mem"))
                {
                    t.Remove(old, "no");
                }

                best = s;
                t.Move(token, "mem");
            }

            t.Judge(token, 0, $"{s.Name}.Score", wins, wins,
                wins ? $"Бал {s.Score} — поки що {word}" : $"Бал {s.Score} не перевершує {best!.Score}");
            return s.Score;
        };

        var source = t.Source("students", students, s => $"{s.Name} {s.Score}");
        Pupil result = (name == "MaxBy" ? source.MaxBy(key) : source.MinBy(key))!;
        t.Emit(result, $"{name} повертає елемент, а не бал");
        t.Finish($"{(name == "MaxBy" ? "Max" : "Min")} повернув би лише число {result.Score}.");

        return t.Check($"{result.Name} {result.Score}");
    }

    private static Scene MaxBy() => Extreme("max-by", "MaxBy", (a, b) => a > b, "найбільший");

    private static Scene MinBy() => Extreme("min-by", "MinBy", (a, b) => a < b, "найменший");

    private static Trace Folding(string id, string name, string source, string argument)
    {
        string card = argument.Contains('\n') ? "seed, step, result" : argument.Length > 40 ? "(best, word) => …" : argument;
        var t = new Trace(id, name).From(source).Then("Aggregate", argument, card).Memory("накопичувач").Output("значення");
        t.UnclaimedIsRejected = false;
        return t;
    }

    private static Scene AggregateSeed()
    {
        int[] numbers = [2, 3, 4];
        var t = Folding("aggregate", "Aggregate", "numbers", "1, (total, next) => total * next");
        t.SetChip("1");

        t.Start("Накопичувач починається з seed = 1.");
        int result = t.Source("numbers", numbers).Aggregate(1, (total, next) =>
        {
            int value = total * next;
            t.SetChip(value.ToString());
            t.Add($"{total} * {next} = {value}", 0, new CallInfo(0, $"{total} * {next}", value.ToString(), null));
            return value;
        });
        t.Finish("Останнє значення накопичувача і є відповіддю.", value: result.ToString());

        return t.Check(numbers.Aggregate(1, (a, b) => a * b).ToString());
    }

    private static readonly string[] Animals = ["кіт", "гіпопотам", "лис"];

    private static Scene AggregateNoSeed()
    {
        var t = Folding("aggregate-no-seed", "Без seed", "words", "(best, word) => word.Length > best.Length ? word : best");
        t.PullNote = token =>
        {
            if (token.Index > 0)
            {
                return null;
            }

            t.SetChip(token.Label);
            return $"Без seed накопичувачем стає перший елемент: {token.Label}";
        };

        t.Start("Накопичувача ще немає.");
        string result = t.Source("words", Animals).Aggregate((best, word) =>
        {
            bool better = word.Length > best.Length;
            string longer = better ? word : best;
            t.SetChip(longer);
            string note = better
                ? $"{word.Length} > {best.Length} — накопичувачем стає «{word}»"
                : $"{word.Length} не більше за {best.Length} — лишається «{best}»";
            t.Add(note, 0,
                new CallInfo(0, $"{word.Length} > {best.Length}", longer, null));
            return longer;
        });
        t.Finish("Порожня послідовність у цій формі дала б виняток.", value: result);

        return t.Check("гіпопотам");
    }

    private static Scene AggregateResult()
    {
        int[] numbers = [2, 3, 4];
        var t = Folding("aggregate-result", "З перетворенням", "numbers",
            "(Count: 0, Sum: 0),\n        (state, n) => (state.Count + 1, state.Sum + n),\n        state => $\"{state.Sum} за {state.Count}\"");
        t.SetChip("(0, 0)");

        t.Start("Накопичувач — кортеж (Count, Sum).");
        string result = t.Source("numbers", numbers).Aggregate(
            (Count: 0, Sum: 0),
            (state, n) =>
            {
                var next = (Count: state.Count + 1, Sum: state.Sum + n);
                t.SetChip(next.ToString());
                t.Add($"Додали {n}: кількість {next.Count}, сума {next.Sum}", 0,
                    new CallInfo(0, $"({state.Count} + 1, {state.Sum} + {n})", next.ToString(), null));
                return next;
            },
            state => $"{state.Sum} за {state.Count}");
        t.Finish("Третя функція один раз перетворює накопичувач на відповідь.", value: result);

        return t.Check("9 за 3");
    }

    // ---- множини -------------------------------------------------------------

    private static readonly int[] FirstSet = [1, 2, 2, 3, 4];
    private static readonly int[] SecondSet = [3, 4, 4, 5];

    private static Trace Setting(string id, string name, string source, string argument, string memory)
    {
        var t = new Trace(id, name).From(source).Then(name, argument);

        if (memory.Length > 0)
        {
            t.Memory(memory);
        }

        t.UnclaimedIsRejected = false;
        t.Start();
        return t;
    }

    private static Func<Token, string> Unique(Trace t, int of = -1) => token =>
    {
        if (t.HasChip(token.Label))
        {
            token.State = "no";
            return $"{token.Label} уже є в множині — пропускаємо";
        }

        t.Chip(token.Label);
        return $"{token.Label} ще не траплявся — запам'ятовуємо й віддаємо";
    };

    private static Scene Distinct()
    {
        var t = Setting("distinct", "Distinct", "first", "", "множина бачених");
        t.PullNote = Unique(t);

        t.Results(t.Source("first", FirstSet).Distinct());
        t.Finish("Повтори прибрано, порядок першої появи збережено.");

        return t.Check(FirstSet.Distinct());
    }

    private static Scene Union()
    {
        var t = Setting("union", "Union", "first", "second", "множина бачених");
        t.PullNote = Unique(t);

        t.Results(t.Source("first", FirstSet).Union(t.Source("second", SecondSet)));
        t.Finish("Спочатку все з first, потім нове з second — без повторів.");

        return t.Check(FirstSet.Union(SecondSet));
    }

    private static Scene Intersect()
    {
        var t = Setting("intersect", "Intersect", "first", "second", "множина з second");
        t.PullNote = token =>
        {
            if (token.Source == 1)
            {
                bool known = t.HasChip(token.Label);

                if (!known)
                {
                    t.Chip(token.Label);
                }

                return $"Спершу читається second: {token.Label} {(known ? "уже є" : "у множину")}";
            }

            if (t.HasChip(token.Label))
            {
                t.DropChip(token.Label);
                return $"{token.Label} є в second — віддаємо й прибираємо з множини";
            }

            token.State = "no";
            return $"{token.Label} у множині немає — пропускаємо";
        };

        t.Results(t.Source("first", FirstSet).Intersect(t.Source("second", SecondSet)));
        t.Finish("Лишилися спільні значення.");

        return t.Check(FirstSet.Intersect(SecondSet));
    }

    private static Scene Except()
    {
        var t = Setting("except", "Except", "first", "second", "заборонені: second і вже віддані");
        t.PullNote = token =>
        {
            if (token.Source == 1)
            {
                bool known = t.HasChip(token.Label);

                if (!known)
                {
                    t.Chip(token.Label);
                }

                return $"Спершу читається second: {token.Label} {(known ? "уже є" : "у множину")}";
            }

            if (t.HasChip(token.Label))
            {
                token.State = "no";
                return $"{token.Label} є в множині — пропускаємо";
            }

            t.Chip(token.Label);
            return $"{token.Label} немає в second — віддаємо";
        };

        t.Results(t.Source("first", FirstSet).Except(t.Source("second", SecondSet)));
        t.Finish("Те, що є в first і немає в second, без повторів.");

        return t.Check(FirstSet.Except(SecondSet));
    }

    private static Scene Concat()
    {
        var t = Setting("concat", "Concat", "first", "second", "");

        t.Results(t.Source("first", FirstSet).Concat(t.Source("second", SecondSet)));
        t.Finish("Друга послідовність дописана за першою. Повтори лишаються.");

        return t.Check(FirstSet.Concat(SecondSet));
    }

    private static Scene SequenceEqual()
    {
        int[] left = [1, 2, 3, 4];
        int[] right = [1, 2, 4, 3];
        var t = new Trace("sequence-equal", "SequenceEqual").From("first").Then("SequenceEqual", "second").Output("значення");
        t.UnclaimedIsRejected = false;
        t.Pairs = true;
        t.PullNote = token =>
        {
            if (token.Source == 0)
            {
                return $"З first: {token.Label}";
            }

            Token pair = t.InZone("op0").First(other => other.Source == 0);
            bool same = Equals(pair.Value, token.Value);
            pair.State = token.State = same ? "ok" : "no";
            return $"З second: {token.Label}. {pair.Label} == {token.Label} → {(same ? "true" : "false")}";
        };

        t.Start("Негайний оператор: порівнює попарно.");
        bool result = t.Source("first", left).SequenceEqual(t.Source("second", right));
        t.Finish("Ті самі числа в іншому порядку — вже інша послідовність.", value: Trace.Text(result));

        return t.Check(Trace.Text(left.SequenceEqual(right)));
    }

    // ---- операції за ключем --------------------------------------------------

    private static Scene DistinctBy()
    {
        Point[] marks = [new(1, 1), new(1, 1), new(2, 5)];
        Func<Point, string> show = p => $"({p.X}, {p.Y})";
        var t = Setting("distinct-by", "DistinctBy", "marks", "p => (p.X, p.Y)", "множина ключів");

        t.Results(t.Source("marks", marks, show).DistinctBy(p =>
        {
            KeyCheck(t, p, show(p), $"({p.X}, {p.Y})");
            return (p.X, p.Y);
        }));
        t.Finish("Точки — різні об'єкти класу, але ключі в них однакові.");

        return t.Check(marks.DistinctBy(p => (p.X, p.Y)), show);
    }

    private static readonly Student[] Roster = [new(1, "Олена"), new(2, "Богдан"), new(3, "Ірина")];

    private static string Numbered(Student s) => $"{s.Id} · {s.Name}";

    // перший із таким ключем проходить, наступні — ні
    private static void KeyCheck(Trace t, object item, string label, string key)
    {
        Token token = t.Find(item);
        bool seen = t.HasChip(key);

        if (!seen)
        {
            t.Chip(key);
        }

        t.Judge(token, 0, $"ключ {key}", !seen, !seen,
            seen ? $"Ключ {key} уже був — пропускаємо: {label}" : $"Ключ {key} новий — {label} проходить");
    }

    private static Scene UnionBy()
    {
        Student[] newcomers = [new(3, "Ірина"), new(4, "Марко")];
        var t = Setting("union-by", "UnionBy", "students", "newcomers, s => s.Id", "множина ключів");

        t.Results(t.Source("students", Roster, Numbered).UnionBy(t.Source("newcomers", newcomers, Numbered), s =>
        {
            KeyCheck(t, s, s.Name, s.Id.ToString());
            return s.Id;
        }));
        t.Finish("Ірина з id 3 потрапила один раз — з першої колекції.");

        return t.Check(Roster.UnionBy(newcomers, s => s.Id), Numbered);
    }

    private static Func<Token, string?> Keys(Trace t) => token =>
    {
        if (token.Source != 1)
        {
            return null;
        }

        if (!t.HasChip(token.Label))
        {
            t.Chip(token.Label);
        }

        return $"Спершу читаються ключі: {token.Label}";
    };

    private static Scene IntersectBy()
    {
        int[] expelled = [2];
        var t = Setting("intersect-by", "IntersectBy", "students", "expelled, s => s.Id", "ключі з expelled");
        t.PullNote = Keys(t);

        t.Results(t.Source("students", Roster, Numbered).IntersectBy(t.Source("expelled", expelled), s =>
        {
            Token token = t.Find(s);
            string key = s.Id.ToString();
            bool found = t.HasChip(key);
            t.DropChip(key);
            t.Judge(token, 0, $"ключ {key}", found, found,
                found ? $"Ключ {key} є в expelled — {s.Name} проходить" : $"Ключа {key} в expelled немає");
            return s.Id;
        }));
        t.Finish("Другий аргумент — послідовність ключів, а не студентів.");

        return t.Check(Roster.IntersectBy(expelled, s => s.Id), Numbered);
    }

    private static Scene ExceptBy()
    {
        int[] expelled = [2];
        var t = Setting("except-by", "ExceptBy", "students", "expelled, s => s.Id", "заборонені ключі");
        t.PullNote = Keys(t);

        t.Results(t.Source("students", Roster, Numbered).ExceptBy(t.Source("expelled", expelled), s =>
        {
            Token token = t.Find(s);
            string key = s.Id.ToString();
            bool banned = t.HasChip(key);

            if (!banned)
            {
                t.Chip(key);
            }

            t.Judge(token, 0, $"ключ {key}", !banned, !banned,
                banned ? $"Ключ {key} серед заборонених — пропускаємо: {s.Name}" : $"Ключ {key} дозволений — {s.Name} проходить");
            return s.Id;
        }));
        t.Finish("Лишилися всі, чиїх ключів немає в expelled.");

        return t.Check(Roster.ExceptBy(expelled, s => s.Id), Numbered);
    }

    // ---- Zip та краї ---------------------------------------------------------

    private static Scene Zip()
    {
        string[] names = ["Олена", "Богдан", "Ірина"];
        int[] scores = [91, 68];
        var t = new Trace("zip", "Zip").From("names").Then("Zip", "scores, (name, score) => $\"{name} {score}\"", "scores, …");
        t.Pairs = true;

        t.Start();
        t.Source("names", names).Zip(t.Source("scores", scores), (name, score) =>
            {
                t.Remove(t.Find(name), "ok");
                t.Remove(t.Find(score), "ok");
                string pair = $"{name} {score}";
                t.Produce(pair, pair, $"Пара за позицією: {pair}");
                return pair;
            })
            .ToList();
        t.Finish("Ірині пари немає: Zip зупиняється на коротшій послідовності.");

        return t.Check(names.Zip(scores, (name, score) => $"{name} {score}"));
    }

    private static Scene Edge(string id, string name, string argument, int[] scores, Func<IEnumerable<int>, IEnumerable<int>> apply, Func<int, string> spawned, string finish)
    {
        var t = new Trace(id, name).From("scores").Then(name, argument);
        t.Start();

        foreach (int item in apply(t.Source("scores", scores)))
        {
            if (t.TryFind(item) is null)
            {
                t.Produce(item.ToString(), item, spawned(item));
            }
            else
            {
                t.Emit(item);
            }
        }

        t.Finish(finish);

        return t.Check(apply(scores));
    }

    private static Scene Prepend() =>
        Edge("prepend", "Prepend", "100", [91, 68], s => s.Prepend(100),
            v => $"Prepend віддає {v} першим: джерело ще не читалося", "Нова послідовність, масив scores не змінився.");

    private static Scene Append() =>
        Edge("append", "Append", "0", [91, 68], s => s.Append(0),
            v => $"Джерело закінчилося — Append додає {v}", "Нова послідовність, масив scores не змінився.");

    private static Scene DefaultIfEmptyNone() =>
        Edge("default-if-empty", "DefaultIfEmpty", "-1", [], s => s.DefaultIfEmpty(-1),
            v => $"Джерело порожнє — замість нього один елемент {v}", "Послідовність більше не порожня.");

    private static Scene DefaultIfEmptySome() =>
        Edge("default-if-empty-some", "DefaultIfEmpty", "-1", [91, 68], s => s.DefaultIfEmpty(-1),
            v => $"Додано {v}", "Джерело не порожнє, тому значення за замовчуванням не знадобилось.");
}
