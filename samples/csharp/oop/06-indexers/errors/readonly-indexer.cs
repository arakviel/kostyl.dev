// CS0200: індексатор без set не можна записати
Squares squares = new Squares();
squares[3] = 10;

class Squares
{
    public int this[int number] => number * number;
}
