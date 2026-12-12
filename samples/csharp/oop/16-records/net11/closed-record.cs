// C# 15: closed-ієрархія, switch без гілки _ повний
Payment payment = new Card("4149");

string text = payment switch
{
    Cash => "готівка",
    Card card => $"картка *{card.Last4}",
};
Console.WriteLine(text);

closed record Payment;

sealed record Cash : Payment;

sealed record Card(string Last4) : Payment;
