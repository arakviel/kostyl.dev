// Метод Slice(start, length) додає підтримку діапазонів
Sentence sentence = new Sentence("один два три чотири п'ять");

Console.WriteLine(sentence[1..3].Text());
Console.WriteLine(sentence[..2].Text());
Console.WriteLine(sentence[3..].Text());
Console.WriteLine(sentence[^2..].Text());

class Sentence
{
    private readonly string[] _words;

    public Sentence(string text)
    {
        _words = text.Split(' ');
    }

    public int Length => _words.Length;

    public string this[int index] => _words[index];

    public Sentence Slice(int start, int length)
    {
        return new Sentence(string.Join(' ', _words, start, length));
    }

    public string Text() => string.Join(' ', _words);
}
