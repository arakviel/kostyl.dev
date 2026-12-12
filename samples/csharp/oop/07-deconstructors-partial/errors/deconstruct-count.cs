// CS8129: немає Deconstruct з трьома параметрами
var (x, y, z) = new Point();

class Point
{
    public void Deconstruct(out int x, out int y) { x = 1; y = 2; }
}
