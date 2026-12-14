// Об'єкт, що переживає збирання, переходить у старше покоління
byte[] kept = new byte[100];

Console.WriteLine($"новий об'єкт:    покоління {GC.GetGeneration(kept)}");

for (int i = 1; i <= 3; i++)
{
    GC.Collect();
    Console.WriteLine($"після збирань {i}: покоління {GC.GetGeneration(kept)}");
}

Console.WriteLine($"найстарше покоління: {GC.MaxGeneration}");
