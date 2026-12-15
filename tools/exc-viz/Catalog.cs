// Сцени повторюють приклади лекцій про винятки. Виклики r.* лише записують кроки:
// порядок фільтрів, finally і catch — той, у якому їх справді виконав runtime.
namespace ExcViz;

public static class Catalog
{
    // ---- filter-order.cs --------------------------------------------------------

    private const string PassesCode = """
        try
        {
            Work();
        }
        catch (InvalidOperationException) when (Ask())
        {
            Console.WriteLine("3. catch");
        }

        static void Work()
        {
            try
            {
                throw new InvalidOperationException();
            }
            finally
            {
                Console.WriteLine("2. finally у Work");
            }
        }

        static bool Ask()
        {
            Console.WriteLine("1. фільтр");
            return true;
        }
        """;

    public static Scene TwoPasses()
    {
        var r = new Recorder("two-passes", "Два проходи", PassesCode);
        r.Push("main", "Main", ("catch", "catch (InvalidOperationException) when (Ask())"));
        r.Step("Work();", "Main заходить у try й викликає Work.");

        try
        {
            Work(r);
        }
        catch (InvalidOperationException) when (Ask(r))
        {
            r.Phase = "unwind";
            r.At = "main";
            r.Pop("work");
            r.Mark("main", "catch", "run");
            r.Step("catch (InvalidOperationException)", "Кадр Work знятий зі стека, тепер виконується тіло catch.");
            r.Print("3. catch");
            r.Phase = "done";
            r.At = null;
            r.Mark("main", "catch", "done");
            r.Step("3. catch", "Порядок: фільтр, потім finally, потім catch.");
        }

        return r.Check("1. фільтр", "2. finally у Work", "3. catch");
    }

    private static void Work(Recorder r)
    {
        r.Push("work", "Work", ("finally", "finally"));
        r.Step("static void Work()", "На стеку два кадри: Main і Work.");

        try
        {
            r.Phase = "search";
            r.At = "work";
            r.Error = "InvalidOperationException";
            r.Step("throw new InvalidOperationException()", "Виняток кинуто. Перший прохід: runtime шукає catch і поки нічого не знімає зі стека.");
            r.Step("try", "У Work є лише finally, а catch немає: шукаємо далі, у викликача.", nth: 2);
            throw new InvalidOperationException();
        }
        finally
        {
            r.Phase = "unwind";
            r.At = "work";
            r.Mark("work", "finally", "run");
            r.Step("2. finally у Work", "Лише тепер другий прохід: дорогою до catch виконується finally у Work.");
            r.Print("2. finally у Work");
            r.Mark("work", "finally", "done");
            r.Step("2. finally у Work", "finally виконано, кадр Work можна знімати.");
        }
    }

    private static bool Ask(Recorder r)
    {
        r.At = "main";
        r.Mark("main", "catch", "ask");
        r.Step("catch (InvalidOperationException) when (Ask())", "Тип підходить, тож runtime обчислює фільтр. Work досі на стеку, його finally ще не виконано.");
        r.Print("1. фільтр");
        r.Step("1. фільтр", "Фільтр виконується раніше за finally, хоча стоїть вище по стеку.");
        r.Mark("main", "catch", "yes");
        r.Step("return true", "Фільтр повернув true: catch знайдено, перший прохід закінчено.");
        return true;
    }

    // ---- unwind.cs ---------------------------------------------------------------

    private const string UnwindCode = """
        try
        {
            Console.WriteLine("Main: виклик A");
            A();
            Console.WriteLine("Main: після A (не буде надруковано)");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Main: catch — {ex.Message}");
        }

        static void A()
        {
            try
            {
                Console.WriteLine("  A: виклик B");
                B();
                Console.WriteLine("  A: після B (не буде надруковано)");
            }
            finally
            {
                Console.WriteLine("  A: finally");
            }
        }

        static void B()
        {
            try
            {
                Console.WriteLine("    B: виклик C");
                C();
            }
            catch (FormatException)
            {
                Console.WriteLine("    B: catch FormatException (не підходить)");
            }
            finally
            {
                Console.WriteLine("    B: finally");
            }
        }

        static void C()
        {
            Console.WriteLine("      C: throw");
            throw new InvalidOperationException("зламалось у C");
        }
        """;

    public static Scene Unwind()
    {
        var r = new Recorder("unwind", "Розмотування стека", UnwindCode);
        r.Push("main", "Main", ("catch", "catch (InvalidOperationException)"));
        r.Print("Main: виклик A");
        r.Step("Main: виклик A", "Main заходить у try.");

        try
        {
            A(r);
            r.Print("Main: після A (не буде надруковано)");
        }
        // фільтр тут лише записує мить, коли runtime знайшов catch
        catch (InvalidOperationException ex) when (Found(r))
        {
            r.Phase = "unwind";
            r.At = "main";
            r.Pop("a");
            r.Mark("main", "catch", "run");
            r.Step("catch (InvalidOperationException ex)", "Усі кадри над Main зняті. Виконується тіло catch.");
            r.Print($"Main: catch — {ex.Message}");
            r.Phase = "done";
            r.At = null;
            r.Mark("main", "catch", "done");
            r.Step("Main: catch", "Рядки «після A» та «після B» не виконалися.");
        }

        return r.Check("Main: виклик A", "  A: виклик B", "    B: виклик C", "      C: throw", "    B: finally", "  A: finally", "Main: catch — зламалось у C");
    }

    private static bool Found(Recorder r)
    {
        r.At = "main";
        r.Mark("main", "catch", "yes");
        r.Step("catch (InvalidOperationException ex)", "У Main catch із відповідним типом. Перший прохід закінчено: маршрут відомий, а всі кадри ще на місці.");
        return true;
    }

    private static void A(Recorder r)
    {
        r.Push("a", "A", ("finally", "finally"));

        try
        {
            r.Print("  A: виклик B");
            r.Step("A: виклик B", "A заходить у свій try й викликає B.");
            B(r);
            r.Print("  A: після B (не буде надруковано)");
        }
        finally
        {
            r.Phase = "unwind";
            r.At = "a";
            r.Pop("b");
            r.Mark("a", "finally", "run");
            r.Step("A: finally", "Кадр B знятий. Наступний finally — у A.");
            r.Print("  A: finally");
            r.Mark("a", "finally", "done");
            r.Step("A: finally", "finally в A виконано.");
        }
    }

    private static void B(Recorder r)
    {
        r.Push("b", "B", ("catch", "catch (FormatException)"), ("finally", "finally"));

        try
        {
            r.Print("    B: виклик C");
            r.Step("B: виклик C", "B заходить у try й викликає C.");
            C(r);
        }
        catch (FormatException)
        {
            r.Print("    B: catch FormatException (не підходить)");
        }
        finally
        {
            r.Phase = "unwind";
            r.At = "b";
            r.Pop("c");
            r.Mark("b", "finally", "run");
            r.Step("B: finally", "Другий прохід почався знизу: кадр C знятий, виконується finally у B.");
            r.Print("    B: finally");
            r.Mark("b", "finally", "done");
            r.Step("B: finally", "finally в B виконано.");
        }
    }

    private static void C(Recorder r)
    {
        r.Push("c", "C");
        r.Print("      C: throw");
        r.Step("C: throw", "Найглибший виклик. На стеку чотири кадри.");

        r.Phase = "search";
        r.At = "c";
        r.Error = "InvalidOperationException";
        r.Step("throw new InvalidOperationException", "Виняток кинуто. У C немає catch: перший прохід іде вгору по викликах.");

        r.At = "b";
        r.Mark("b", "catch", "no");
        r.Step("catch (FormatException)", "У B є catch, але для FormatException: тип не підходить.");

        r.At = "a";
        r.Step("static void A()", "В A лише finally: це не catch, шукаємо далі.");

        throw new InvalidOperationException("зламалось у C");
    }

    // ---- filter-vs-throw.cs -------------------------------------------------------

    private const string RethrowCode = """
        Console.WriteLine("if і throw;");
        try
        {
            try
            {
                Fail();
            }
            catch (TimeoutException ex)
            {
                if (!ex.Message.Contains("банк")) throw;
                Console.WriteLine("  банк не відповідає");
            }
            catch (Exception)
            {
                Console.WriteLine("  загальний обробник");
            }
        }
        catch (Exception)
        {
            Console.WriteLine("  виняток вийшов назовні");
        }

        Console.WriteLine("when");
        try
        {
            Fail();
        }
        catch (TimeoutException ex) when (ex.Message.Contains("банк"))
        {
            Console.WriteLine("  банк не відповідає");
        }
        catch (Exception)
        {
            Console.WriteLine("  загальний обробник");
        }

        static void Fail() => throw new TimeoutException("пошта не відповідає");
        """;

    public static Scene Rethrow()
    {
        var r = new Recorder("rethrow", "throw; чи when", RethrowCode);
        r.Print("if і throw;");
        r.Push("outer", "зовнішній try", ("all", "catch (Exception)"));
        r.Push("inner", "внутрішній try", ("timeout", "catch (TimeoutException)"), ("all", "catch (Exception)"));
        r.Step("Fail();", "Два вкладені try. Викликаємо Fail.");

        try
        {
            try
            {
                Fail(r);
            }
            catch (TimeoutException ex)
            {
                r.Pop("fail");
                r.At = "inner";
                r.Mark("inner", "timeout", "run");
                r.Step("if (!ex.Message.Contains", "Тип підійшов, тому виконання вже всередині catch.");

                if (!ex.Message.Contains("банк"))
                {
                    r.Phase = "search";
                    r.Mark("inner", "timeout", "done");
                    r.Step("if (!ex.Message.Contains", "throw; кидає той самий виняток далі. Він виходить з усього try: сусідній catch (Exception) уже не розглядається.");
                    throw;
                }
            }
            catch (Exception)
            {
                r.Print("  загальний обробник");
            }
        }
        catch (Exception)
        {
            r.Phase = "unwind";
            r.At = "outer";
            r.Pop("inner");
            r.Mark("outer", "all", "run");
            r.Step("catch (Exception)", "Його спіймав зовнішній catch.", nth: 2);
            r.Print("  виняток вийшов назовні");
            r.Mark("outer", "all", "done");
            r.Step("виняток вийшов назовні", "Внутрішній «загальний обробник» так і не спрацював.");
        }

        r.Clear();
        r.Phase = "run";
        r.At = null;
        r.Error = null;
        r.Print("when");
        r.Push("try", "try", ("timeout", "catch (TimeoutException) when"), ("all", "catch (Exception)"));
        r.Step("Console.WriteLine(\"when\")", "Та сама помилка, але умова тепер у фільтрі.");

        try
        {
            Fail(r);
        }
        catch (TimeoutException ex) when (Check(r, ex.Message.Contains("банк")))
        {
            r.Print("  банк не відповідає");
        }
        catch (Exception)
        {
            r.Phase = "unwind";
            r.At = "try";
            r.Pop("fail");
            r.Mark("try", "all", "run");
            r.Step("catch (Exception)", "Підійшов наступний catch того самого try.", nth: 3);
            r.Print("  загальний обробник");
            r.Phase = "done";
            r.At = null;
            r.Mark("try", "all", "done");
            r.Step("загальний обробник", "Хибний фільтр означає «цей блок не підходить», а пошук триває.", nth: 2);
        }

        return r.Check("if і throw;", "  виняток вийшов назовні", "when", "  загальний обробник");
    }

    private static bool Check(Recorder r, bool result)
    {
        r.At = "try";
        r.Mark("try", "timeout", "ask");
        r.Step("catch (TimeoutException ex) when", "Фільтр обчислюється до входу в catch: Fail ще на стеку.");
        r.Mark("try", "timeout", result ? "yes" : "no");
        r.Mark("try", "all", "yes");
        r.Step("catch (TimeoutException ex) when", "Фільтр дав false. Runtime переходить до наступного catch цього ж try.");
        return result;
    }

    private static void Fail(Recorder r)
    {
        r.Push("fail", "Fail");
        r.Phase = "search";
        r.At = "fail";
        r.Error = "TimeoutException";
        r.Step("static void Fail()", "Fail кидає TimeoutException з текстом про пошту.");
        throw new TimeoutException("пошта не відповідає");
    }
}
