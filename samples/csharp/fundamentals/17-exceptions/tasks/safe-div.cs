// Розв'язок «Спробуйте: розрізнити помилки»: три різні причини — три різні повідомлення
string[] lines = ["10/2", "7/0", "x/3", "5", "8/0.5"];

foreach (string line in lines)
{
    try
    {
        string[] parts = line.Split('/');
        int a = int.Parse(parts[0]);
        int b = int.Parse(parts[1]);
        Console.WriteLine($"{line} = {a / b}");
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine($"{line}: ділення на нуль");
    }
    catch (FormatException)
    {
        Console.WriteLine($"{line}: операнд не є цілим числом");
    }
    catch (IndexOutOfRangeException)
    {
        Console.WriteLine($"{line}: немає дільника");
    }
}
