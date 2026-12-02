#pragma warning disable CS0649
// CS9035: required-поле не задано в ініціалізаторі
Mail mail = new Mail { subject = "Привіт" };

class Mail
{
    public required string to;
    public string subject = "";
}
