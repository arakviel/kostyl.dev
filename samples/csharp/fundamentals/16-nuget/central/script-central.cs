#:package Humanizer.Core

using Humanizer;

// Версію пакета бере Directory.Packages.props із цієї папки
Console.WriteLine(TimeSpan.FromHours(26).Humanize());
