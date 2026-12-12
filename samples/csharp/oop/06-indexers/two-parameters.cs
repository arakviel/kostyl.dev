// Кілька параметрів: ігрове поле за рядком і стовпцем
Board board = new Board();
board[0, 0] = 'X';
board[1, 1] = 'O';
board[0, 2] = 'X';

for (int row = 0; row < Board.Size; row++)
{
    Console.WriteLine($"{board[row, 0]} {board[row, 1]} {board[row, 2]}");
}

try
{
    board[1, 1] = 'X';
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

class Board
{
    public const int Size = 3;

    private readonly char[,] _cells = new char[Size, Size];

    public Board()
    {
        for (int row = 0; row < Size; row++)
        {
            for (int column = 0; column < Size; column++)
            {
                _cells[row, column] = '.';
            }
        }
    }

    public char this[int row, int column]
    {
        get => _cells[row, column];
        set
        {
            if (_cells[row, column] != '.')
            {
                throw new InvalidOperationException($"клітинка [{row}, {column}] зайнята");
            }
            _cells[row, column] = value;
        }
    }
}
