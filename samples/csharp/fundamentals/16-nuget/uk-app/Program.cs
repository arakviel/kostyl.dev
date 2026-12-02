using System.Globalization;
using Humanizer;

// Прямо підключено лише Humanizer.Core.uk, але тип Humanizer доступний:
// Humanizer.Core прийшов як транзитивна залежність
CultureInfo uk = new("uk-UA");
Console.WriteLine(1991.ToWords(uk));
Console.WriteLine(TimeSpan.FromDays(40).Humanize(2, uk));
