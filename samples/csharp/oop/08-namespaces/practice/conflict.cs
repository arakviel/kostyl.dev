// Практичне завдання 2: два класи Message
using Email;
using Sms;
using SmsMessage = Sms.Message;
using EmailMessage = Email.Message;

EmailMessage email = new EmailMessage("Звіт готовий");
SmsMessage sms = new SmsMessage("Код: 4821");

Console.WriteLine(email.Send());
Console.WriteLine(sms.Send());

namespace Email
{
    class Message
    {
        private readonly string _text;

        public Message(string text) => _text = text;

        public string Send() => $"лист: {_text}";
    }
}

namespace Sms
{
    class Message
    {
        private readonly string _text;

        public Message(string text) => _text = text;

        public string Send() => $"SMS ({_text.Length} символів): {_text}";
    }
}
