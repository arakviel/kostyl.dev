// required: обов'язкові поля, які треба задати в ініціалізаторі
Mail mail = new Mail
{
    to = "olena@example.com",
    subject = "Привіт",
};
Console.WriteLine(mail.Describe());

Mail withBody = new Mail
{
    to = "taras@example.com",
    subject = "Звіт",
    body = "Дані в додатку.",
};
Console.WriteLine(withBody.Describe());

class Mail
{
    public required string to;
    public required string subject;
    public string body = "";

    public string Describe()
    {
        return $"{to}: {subject}{(body.Length > 0 ? " — " + body : "")}";
    }
}
