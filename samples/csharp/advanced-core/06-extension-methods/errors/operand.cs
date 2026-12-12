// Обидва операнди чужі для блока
record struct Size(int Width, int Height);

static class Operators
{
    extension(Size)
    {
        public static int operator +(int left, int right) => left - right;
    }

    extension(Size size)
    {
        public void operator +=(Size other) { }
    }
}
