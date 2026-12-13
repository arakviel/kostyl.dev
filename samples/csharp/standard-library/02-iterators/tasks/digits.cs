// Перебір рядка енумератором вручну
string text = "a1b2c34";
int sum = 0;

IEnumerator<char> cursor = text.GetEnumerator();

while (cursor.MoveNext())
{
    if (char.IsDigit(cursor.Current))
    {
        sum += cursor.Current - '0';
    }
}

cursor.Dispose();
Console.WriteLine(sum);
