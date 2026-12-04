// CS0723 і CS0712: статичний клас не може бути типом змінної й не створюється через new
Temperature t = new Temperature();

static class Temperature
{
    public static double ToKelvin(double celsius) => celsius + 273.15;
}
