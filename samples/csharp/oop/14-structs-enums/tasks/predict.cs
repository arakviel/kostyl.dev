Pixel first = new Pixel();
Pixel[] screen = [first, first];

screen[0].Brightness = 10;
first.Brightness = 5;

Pixel second = screen[0];
second.Brightness = 7;

object box = second;
second.Brightness = 9;

Console.WriteLine($"{first.Brightness} {screen[0].Brightness} {screen[1].Brightness}");
Console.WriteLine($"{second.Brightness} {((Pixel)box).Brightness}");

struct Pixel
{
    public int Brightness { get; set; }
}
