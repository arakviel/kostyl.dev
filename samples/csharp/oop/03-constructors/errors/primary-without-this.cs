// CS8862: другий конструктор класу з первинним конструктором має викликати this(...)
Point point = new Point();

class Point(int x, int y)
{
    public int x = x;
    public int y = y;

    public Point()
    {
    }
}
