using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

foreach (var symbol in new[] { 'A', 'a', '0', 'ї', '€' })
{
    int code = symbol;
    var utf8 = BitConverter.ToString(Encoding.UTF8.GetBytes(symbol.ToString())).Replace('-', ' ');
    Console.WriteLine($"{symbol}  U+{code:X4}  {code,5}   UTF-8: {utf8}");
}

// ті самі байти, прочитані з неправильним кодуванням
var bytes = Encoding.UTF8.GetBytes("їжак");
Console.WriteLine($"байтів: {bytes.Length}");
Console.WriteLine($"як Windows-1251: {Encoding.GetEncoding(1251).GetString(bytes)}");
Console.WriteLine($"як UTF-8: {Encoding.UTF8.GetString(bytes)}");
