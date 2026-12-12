// using дозволяє писати коротке ім'я замість повного
using System.Text;
using Geometry;

StringBuilder builder = new StringBuilder();
builder.Append(Circle.Area(2).ToString("F2"));
Console.WriteLine($"площа: {builder}");

namespace Geometry
{
    static class Circle
    {
        public static double Area(double radius) => Math.PI * radius * radius;
    }
}
