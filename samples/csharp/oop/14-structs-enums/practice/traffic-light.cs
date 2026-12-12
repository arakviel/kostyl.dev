Light light = Light.Red;
int time = 0;

for (int step = 0; step < 6; step++)
{
    int seconds = light.Duration();
    Console.WriteLine($"{time,3} с: {light,-6} {seconds} с");

    time += seconds;
    light = light.Next();
}

enum Light
{
    Red,
    Green,
    Yellow
}

static class LightRules
{
    public static int Duration(this Light light) => light switch
    {
        Light.Red => 30,
        Light.Green => 25,
        Light.Yellow => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(light))
    };

    public static Light Next(this Light light) => light switch
    {
        Light.Red => Light.Green,
        Light.Green => Light.Yellow,
        Light.Yellow => Light.Red,
        _ => throw new ArgumentOutOfRangeException(nameof(light))
    };
}
