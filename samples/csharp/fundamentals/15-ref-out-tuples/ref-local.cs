// Поглиблений розділ: ref-локальні змінні і ref-повернення
int[] data = [10, 20, 30];

ref int slot = ref data[1];       // slot — псевдонім елемента масиву
slot = 99;
Console.WriteLine($"після slot = 99: {string.Join(", ", data)}");

ref int found = ref Find(data, 30);
found = 0;                        // змінюється елемент масиву, а не його копія
Console.WriteLine($"після found = 0: {string.Join(", ", data)}");

int copy = Find(data, 99);        // без ref — звичайне копіювання значення
copy = -1;
Console.WriteLine($"після copy = -1: {string.Join(", ", data)}");

static ref int Find(int[] items, int value)
{
    for (int i = 0; i < items.Length; i++)
    {
        if (items[i] == value)
            return ref items[i];
    }
    throw new ArgumentException("значення немає в масиві");
}
