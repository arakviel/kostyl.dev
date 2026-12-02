#:package Humanizer.Core@3.0.10
#:package Humanizer.Core.uk@3.0.10

using System.Globalization;
using Humanizer;

// Розв'язок практичного завдання 1: звіт українською з одним пакетом локалізації
CultureInfo uk = new("uk-UA");
int files = 21;
TimeSpan elapsed = TimeSpan.FromSeconds(3725);

Console.WriteLine($"Оброблено файлів: {files.ToWords(uk)}");
Console.WriteLine($"Тривалість: {elapsed.Humanize(3, uk)}");
Console.WriteLine($"Залишилось: {TimeSpan.FromDays(9).Humanize(1, uk)}");
