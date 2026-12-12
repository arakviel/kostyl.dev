// CS0121: два Deconstruct з однаковою кількістю параметрів
(int x, int y) = new Point();

class Point
{
    public void Deconstruct(out int x, out int y) { x = 1; y = 2; }

    public void Deconstruct(out string x, out string y) { x = ""; y = ""; }
}
