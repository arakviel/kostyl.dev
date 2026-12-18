using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

foreach (var value in new[] { 1.0f, -2.5f, 0.1f, 0.0f, -0.0f, float.PositiveInfinity, float.NaN })
{
    uint pattern = BitConverter.SingleToUInt32Bits(value);
    var bits = Convert.ToString((long)pattern, 2).PadLeft(32, '0');
    Console.WriteLine($"{value,8}  0x{pattern:X8}  {bits[..1]} {bits[1..9]} {bits[9..]}");
}

Console.WriteLine($"0.1 + 0.2 = {0.1 + 0.2}");
Console.WriteLine($"0.1 + 0.2 == 0.3: {0.1 + 0.2 == 0.3}");
Console.WriteLine($"|0.1 + 0.2 - 0.3| < 1e-9: {Math.Abs(0.1 + 0.2 - 0.3) < 1e-9}");

float big = 16_777_216f;                       // 2 у степені 24
Console.WriteLine($"{big} + 1 = {big + 1f}");
float first = float.NaN, second = float.NaN;
Console.WriteLine($"NaN == NaN: {first == second}");
