// Практичне завдання 4: перевантажені конструктори, this(...) і фабричний метод
Matrix rect = new Matrix(2, 3);
rect.Set(0, 1, 5);
rect.Set(1, 2, 7);
Console.WriteLine(rect.Describe());

Matrix square = new Matrix(2);
Console.WriteLine($"квадратна: {square.Rows()} x {square.Columns()}");

Matrix identity = Matrix.Identity(3);
Console.WriteLine(identity.Describe());

try
{
    rect.Set(5, 5, 1);
}
catch (IndexOutOfRangeException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
}

class Matrix
{
    private int[,] _cells;

    public Matrix(int rows, int columns)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        _cells = new int[rows, columns];
    }

    public Matrix(int size) : this(size, size)
    {
    }

    public static Matrix Identity(int size)
    {
        Matrix result = new Matrix(size);
        for (int i = 0; i < size; i++)
        {
            result.Set(i, i, 1);
        }
        return result;
    }

    public int Rows() => _cells.GetLength(0);

    public int Columns() => _cells.GetLength(1);

    public void Set(int row, int column, int value)
    {
        _cells[row, column] = value;
    }

    public string Describe()
    {
        string text = "";
        for (int i = 0; i < Rows(); i++)
        {
            string line = "";
            for (int j = 0; j < Columns(); j++)
            {
                if (j > 0)
                {
                    line += " ";
                }
                line += _cells[i, j];
            }
            text += (i > 0 ? "\n" : "") + line;
        }
        return text;
    }
}
