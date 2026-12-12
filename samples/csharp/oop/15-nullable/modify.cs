// Value повертає копію: щоб змінити значення, копію змінюють і записують назад
Cursor? cursor = new Cursor { X = 1 };

Cursor copy = cursor.Value;
copy.X = 5;
cursor = copy;

Console.WriteLine(cursor?.X);

struct Cursor
{
    public int X { get; set; }
}
