#:package Humanizer.Core@3.0.10
#:package Humanizer.Core.uk@3.0.10

using System.Globalization;
using Humanizer;

// Файл тягне пакети через директиву #:package, окремого .csproj немає
CultureInfo uk = new("uk-UA");

Console.WriteLine(21.ToWords(uk));
Console.WriteLine(5.Days().Humanize(culture: uk));
Console.WriteLine(TimeSpan.FromMinutes(135).Humanize(2, uk));
Console.WriteLine("ProcessedOrderItems".Humanize());
Console.WriteLine(3.Ordinalize());
