// Приховати номер картки, лишивши останні чотири цифри
using System.Text.RegularExpressions;

string message = "Картка 4111 1111 1111 1234, замовлення 12345678, друга 5500-0000-0000-0004.";

string masked = Regex.Replace(message,
    @"\b\d{4}[ -]?\d{4}[ -]?\d{4}[ -]?(\d{4})\b",
    "**** $1");

Console.WriteLine(masked);
