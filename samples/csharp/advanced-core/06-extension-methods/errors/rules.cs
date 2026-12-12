// Де можна оголосити метод розширення
class NotStatic
{
    public static int One(this string text) => 1;
}

static class Outer
{
    public static class Inner
    {
        public static int Two(this string text) => 2;
    }
}

static class Order
{
    public static int Three(int number, this string text) => 3;
}
