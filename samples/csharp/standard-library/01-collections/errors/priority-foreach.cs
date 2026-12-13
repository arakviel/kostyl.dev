// PriorityQueue не можна обійти foreach
PriorityQueue<string, int> queue = new();

foreach (string item in queue)
{
    Console.WriteLine(item);
}
