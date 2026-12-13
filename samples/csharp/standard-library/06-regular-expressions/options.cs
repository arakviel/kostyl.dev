// Опції змінюють правила зіставлення
using System.Text.RegularExpressions;

Console.WriteLine(Regex.IsMatch("КИЇВ", "київ"));
Console.WriteLine(Regex.IsMatch("КИЇВ", "київ", RegexOptions.IgnoreCase));

string log = "INFO старт\nERROR диск\nERROR мережа";
Console.WriteLine(Regex.Matches(log, "^ERROR.*$").Count);
Console.WriteLine(Regex.Matches(log, "^ERROR.*$", RegexOptions.Multiline).Count);

Console.WriteLine(Regex.Match(log, "INFO.*ERROR").Success);
Console.WriteLine(Regex.Match(log, "INFO.*ERROR", RegexOptions.Singleline).Success);

var phone = new Regex(@"
    ^\+380       # код України
    (?<op>\d{2}) # код оператора
    \d{7}        # номер абонента
    $",
    RegexOptions.IgnorePatternWhitespace);

Console.WriteLine(phone.Match("+380671234567").Groups["op"].Value);
