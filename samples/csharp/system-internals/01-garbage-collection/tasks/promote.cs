// Collect(n) збирає покоління від 0 до n
object first = new();

GC.Collect(0);
GC.Collect(0);
Console.WriteLine($"first після двох Collect(0): {GC.GetGeneration(first)}");

GC.Collect(1);
Console.WriteLine($"first після Collect(1):      {GC.GetGeneration(first)}");

object second = new();
GC.Collect(0);
Console.WriteLine($"second після Collect(0):     {GC.GetGeneration(second)}");
Console.WriteLine($"first після Collect(0):      {GC.GetGeneration(first)}");

GC.KeepAlive(first);
GC.KeepAlive(second);
