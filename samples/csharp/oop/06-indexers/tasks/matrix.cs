// Розв'язок «Спробуйте: матриця в одному масиві»
Matrix matrix = new Matrix(2, 3);
matrix[0, 0] = 1;
matrix[0, 2] = 3;
matrix[1, 0] = 4;

for (int row = 0; row < matrix.Rows; row++)
{
    Console.WriteLine($"{matrix[row, 0]} {matrix[row, 1]} {matrix[row, 2]}");
}

class Matrix
{
    private readonly int[] _cells;

    public int Rows { get; }
    public int Columns { get; }

    public Matrix(int rows, int columns)
    {
        Rows = rows;
        Columns = columns;
        _cells = new int[rows * columns];
    }

    public int this[int row, int column]
    {
        get => _cells[row * Columns + column];
        set => _cells[row * Columns + column] = value;
    }
}
