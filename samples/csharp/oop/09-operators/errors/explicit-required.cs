// CS0266: explicit-перетворення вимагає приведення
Celsius from = 30.0;
double back = new Celsius(20);
Celsius cast = (Celsius)30.0;

class Celsius
{
    public double Degrees { get; }

    public Celsius(double degrees) => Degrees = degrees;

    public static explicit operator double(Celsius celsius) => celsius.Degrees;

    public static explicit operator Celsius(double degrees) => new Celsius(degrees);
}
