// Інтерфейс отримує тип-реалізацію, тому Copy повертає саме його
Note original = new Note("Купити квитки");
List<Note> copies = Duplicate(original, 3);
copies[0].Text = "Здати квитки";

Console.WriteLine(original.Text);
Console.WriteLine(copies[0].Text);
Console.WriteLine(copies.Count);

static List<T> Duplicate<T>(T item, int count) where T : ICopyable<T>
{
    List<T> result = [];

    for (int i = 0; i < count; i++)
    {
        result.Add(item.Copy());
    }

    return result;
}

interface ICopyable<TSelf> where TSelf : ICopyable<TSelf>
{
    TSelf Copy();
}

class Note : ICopyable<Note>
{
    public Note(string text) => Text = text;

    public string Text { get; set; }

    public Note Copy() => new Note(Text);
}
