// Скільки пам'яті виділяють 100 000 викликів (запускайте з -c Release)
const int Calls = 100_000;
Score score = new Score(91);
int total = 0;

for (int i = 0; i < Calls; i++) // перший прохід компілює методи
{
    total += ReadThroughInterface(score) + ReadThroughConstraint(score);
}

long before = GC.GetAllocatedBytesForCurrentThread();

for (int i = 0; i < Calls; i++)
{
    total += ReadThroughInterface(score);
}

long boxed = GC.GetAllocatedBytesForCurrentThread() - before;
before = GC.GetAllocatedBytesForCurrentThread();

for (int i = 0; i < Calls; i++)
{
    total += ReadThroughConstraint(score);
}

long direct = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"параметр IScore:    {boxed} байтів");
Console.WriteLine($"обмеження T:IScore: {direct} байтів");
Console.WriteLine($"сума балів:         {total}");

[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
static int ReadThroughInterface(IScore source) => source.Read();

[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
static int ReadThroughConstraint<T>(T source) where T : IScore => source.Read();

interface IScore
{
    int Read();
}

struct Score : IScore
{
    private readonly int _value;

    public Score(int value) => _value = value;

    public int Read() => _value;
}
