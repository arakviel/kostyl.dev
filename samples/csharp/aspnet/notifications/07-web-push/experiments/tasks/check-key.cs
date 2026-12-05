using System.Buffers.Text;

var publicKey = args[0];
var bytes = Base64Url.DecodeFromChars(publicKey);

Console.WriteLine($"Символів: {publicKey.Length}");
Console.WriteLine($"Байтів: {bytes.Length}");
Console.WriteLine($"Перший байт: 0x{bytes[0]:X2}");
