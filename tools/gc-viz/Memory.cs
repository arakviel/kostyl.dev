// Виділення з ущільненням та покоління: усі адреси, розміри й номери поколінь виміряні тут
using System.Runtime.CompilerServices;

namespace GcViz;

public static partial class Catalog
{
    private const string CompactCode = """
        byte[] a = new byte[40];
        byte[] b = new byte[40];
        byte[] c = new byte[40];
        byte[] d = new byte[40];

        a = null;
        c = null;

        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced,
                   blocking: true, compacting: true);
        """;

    private const string PromoteCode = """
        byte[] kept = new byte[100];

        Console.WriteLine($"новий об'єкт:    покоління {GC.GetGeneration(kept)}");

        for (int i = 1; i <= 3; i++)
        {
            GC.Collect();
            Console.WriteLine($"після збирань {i}: покоління {GC.GetGeneration(kept)}");
        }

        Console.WriteLine($"найстарше покоління: {GC.MaxGeneration}");
        """;

    private const string YoungCode = """
        byte[] old = new byte[100];
        GC.Collect(0);

        byte[] temp = new byte[100];
        temp = null;
        GC.Collect(0);

        Console.WriteLine($"old: покоління {GC.GetGeneration(old)}");
        """;

    private const string LargeCode = """
        byte[] small = new byte[84_000];
        byte[] large = new byte[85_000];

        Console.WriteLine($"byte[84_000]: покоління {GC.GetGeneration(small)}");
        Console.WriteLine($"byte[85_000]: покоління {GC.GetGeneration(large)}");

        GC.Collect();
        """;

    public static SceneSet[] Memory() =>
    [
        new("gc-compact", "Виділення та ущільнення", Compact),
        new("gc-generations", "Покоління", Promote, Young, Large),
    ];

    private static Scene Compact()
    {
        var t = new Tracer("compact", "Ущільнення купи", "strip", CompactCode);
        var holder = new byte[]?[4];
        var sizes = new long[4];
        Allocate(holder, sizes);

        var before = new long[4];

        for (int i = 0; i < 4; i++)
        {
            before[i] = AddressOf(holder, i);
        }

        for (int i = 1; i < 4; i++)
        {
            if (before[i] - before[i - 1] != sizes[i])
            {
                throw new InvalidOperationException($"compact: об'єкти не лежать впритул ({before[i] - before[i - 1]} Б)");
            }
        }

        string[] names = ["a", "b", "c", "d"];

        for (int i = 0; i < 4; i++)
        {
            int id = TrackSlot(t, holder, i, (int)sizes[i]);
            int slot = i;
            t.Local(names[i], () => holder[slot]);
            t.Place(id, slot: i, address: Hex(before[i]));
            t.Step($"byte[] {names[i]} = new", i == 0
                ? $"Виділення дешеве: runtime віддає поточну вільну адресу й зсуває вказівник на розмір об'єкта. Тут це {sizes[i]} байти."
                : $"Наступний об'єкт лягає впритул: адреса на {sizes[i]} байти більша.");
        }

        holder[0] = null;
        t.Step("a = null", "На перший масив більше ніхто не посилається. Пам'ять досі зайнята: збирання ще не було.");
        holder[2] = null;
        t.Step("c = null", "Тепер у купі два живі об'єкти й два мертві впереміш.");

        t.Mark(2, 4);
        t.Step("GC.Collect(", "Позначення: GC іде від коренів b та d і позначає те, що досяжне. Мертві об'єкти він окремо не обходить.");

        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        t.Unmark();
        t.Step("GC.Collect(", "Непозначене — вільна пам'ять. Але вона порізана на дірки між живими об'єктами.");
        t.Verify();

        long b = AddressOf(holder, 1);
        long d = AddressOf(holder, 3);

        if (d - b != sizes[3] || b == before[1] || GenerationOf(holder, 1) != 1)
        {
            throw new InvalidOperationException($"compact: ущільнення не відбулося (d - b = {d - b})");
        }

        t.Place(2, slot: 0, address: Hex(b));
        t.Place(4, slot: 1, address: Hex(d));
        t.Step("blocking: true", "Ущільнення: живі b та d перенесено впритул один до одного (тепер вони в поколінні 1), а посилання переписано на нові адреси.");
        t.Step("blocking: true", "Вільне місце знову суцільне, тож наступний new так само лише зсуне вказівник.");
        GC.KeepAlive(holder);

        return t.Check();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Allocate(byte[]?[] holder, long[] sizes)
    {
        // між виділеннями не повинно бути інших об'єктів, інакше адреси не будуть сусідніми
        for (int i = 0; i < holder.Length; i++)
        {
            long start = GC.GetAllocatedBytesForCurrentThread();
            holder[i] = new byte[40];
            sizes[i] = GC.GetAllocatedBytesForCurrentThread() - start;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static unsafe long AddressOf(byte[]?[] holder, int index)
    {
        fixed (byte* first = holder[index])
        {
            return (long)first;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int GenerationOf(byte[]?[] holder, int index) => GC.GetGeneration(holder[index]!);

    private static string Hex(long address) => $"0x…{address & 0xFFFF:X4}";

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int TrackSlot(Tracer t, byte[]?[] holder, int index, int size) => t.Track(holder[index]!, "byte[40]", size);

    private static Scene Promote()
    {
        var t = new Tracer("promote", "Перехід між поколіннями", "lanes", PromoteCode);
        RunPromote(t);

        return t.Check("новий об'єкт:    покоління 0", "після збирань 1: покоління 1", "після збирань 2: покоління 2",
            "після збирань 3: покоління 2", "найстарше покоління: 2");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void RunPromote(Tracer t)
    {
        byte[] kept = new byte[100];
        int id = t.Track(kept, "byte[100]");
        t.Local("kept", () => kept);
        t.Place(id, gen: GC.GetGeneration(kept));
        t.Step("byte[] kept = new", "Новий об'єкт завжди потрапляє в покоління 0.");

        t.Print($"новий об'єкт:    покоління {GC.GetGeneration(kept)}");
        t.Step("новий об'єкт", "GC.GetGeneration це підтверджує.");

        for (int i = 1; i <= 3; i++)
        {
            int was = GC.GetGeneration(kept);
            GC.Collect();
            t.Verify();
            t.Place(id, gen: GC.GetGeneration(kept));
            t.Step("GC.Collect()", GC.GetGeneration(kept) > was
                ? $"Об'єкт пережив збирання покоління {was} і переходить у покоління {GC.GetGeneration(kept)}."
                : "Покоління 2 — найстарше: далі переходити нікуди.");

            t.Print($"після збирань {i}: покоління {GC.GetGeneration(kept)}");
            t.Step("після збирань", $"Після {i}-го збирання: покоління {GC.GetGeneration(kept)}.");
        }

        t.Print($"найстарше покоління: {GC.MaxGeneration}");
        t.Step("найстарше покоління", "Поколінь три: 0, 1 та 2. Чим старше, тим рідше його збирають.");
        GC.KeepAlive(kept);
    }

    private static Scene Young()
    {
        var t = new Tracer("young", "Збирання лише молодих", "lanes", YoungCode);
        RunYoung(t);
        return t.Check("old: покоління 1");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void RunYoung(Tracer t)
    {
        byte[] old = new byte[100];
        int first = t.Track(old, "byte[100]");
        t.Local("old", () => old);
        t.Place(first, gen: GC.GetGeneration(old));
        t.Step("byte[] old = new", "Об'єкт у поколінні 0.");

        GC.Collect(0);
        t.Verify();
        t.Place(first, gen: GC.GetGeneration(old));
        t.Step("GC.Collect(0)", "Пережив збирання покоління 0 і переїхав у покоління 1.");

        var holder = new byte[]?[1];
        Temporary(t, holder);
        t.Step("byte[] temp = new", "Тимчасовий масив — знову покоління 0.");

        holder[0] = null;
        t.Step("temp = null", "Він уже сміття.");

        GC.Collect(0);
        t.Step("GC.Collect(0)", "Збирання покоління 0 переглядає тільки молодих: мертвий temp зникає, старше покоління не обходиться.", 2);
        t.Verify();

        t.Print($"old: покоління {GC.GetGeneration(old)}");
        t.Step("Console.WriteLine", "old лишився в поколінні 1. Саме тому збирання молодих дешеві: вони не чіпають довгоживучих.");
        GC.KeepAlive(old);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Temporary(Tracer t, byte[]?[] holder)
    {
        holder[0] = new byte[100];
        int id = t.Track(holder[0]!, "byte[100]");
        t.Local("temp", () => holder[0]);
        t.Place(id, gen: GC.GetGeneration(holder[0]!));
    }

    private static Scene Large()
    {
        var t = new Tracer("large", "Великі об'єкти", "lanes", LargeCode);
        RunLarge(t);
        return t.Check("byte[84_000]: покоління 0", "byte[85_000]: покоління 2");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void RunLarge(Tracer t)
    {
        byte[] small = new byte[84_000];
        int first = t.Track(small, "byte[84_000]");
        t.Local("small", () => small);
        t.Place(first, gen: GC.GetGeneration(small));
        t.Step("byte[] small = new", "84 000 елементів — ще звичайний об'єкт: покоління 0.");

        byte[] large = new byte[85_000];
        int second = t.Track(large, "byte[85_000]");
        t.Local("large", () => large);
        t.Place(second, gen: 3);
        t.Step("byte[] large = new", "Від 85 000 байтів об'єкт одразу потрапляє в купу великих об'єктів (LOH).");

        t.Print($"byte[84_000]: покоління {GC.GetGeneration(small)}");
        t.Step("byte[84_000]: покоління", "Малий масив — покоління 0.");
        t.Print($"byte[85_000]: покоління {GC.GetGeneration(large)}");
        t.Step("byte[85_000]: покоління", "Для великого GetGeneration повертає 2: LOH збирається разом із поколінням 2.");

        GC.Collect();
        t.Verify();
        t.Place(first, gen: GC.GetGeneration(small));
        t.Step("GC.Collect()", "Малий масив перейшов у покоління 1. Великий лишився в LOH: його не копіюють між поколіннями.");
        GC.KeepAlive(small);
        GC.KeepAlive(large);
    }
}
