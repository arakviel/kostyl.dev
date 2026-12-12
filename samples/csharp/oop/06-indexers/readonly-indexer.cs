// Індексатор лише з get: значення обчислюється, а не зберігається
Squares squares = new Squares();
Console.WriteLine($"{squares[3]}, {squares[12]}, {squares[100]}");

class Squares
{
    public int this[int number] => number * number;
}
