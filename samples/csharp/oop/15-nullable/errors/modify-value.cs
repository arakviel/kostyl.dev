// Присвоїти властивість через Value не можна: це копія
Cursor? cursor = new Cursor();
cursor.Value.X = 5;

struct Cursor
{
    public int X { get; set; }
}
