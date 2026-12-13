// Другий OrderBy сортує все заново, а не доповнює перший
string[] words = ["слива", "ківі", "айва", "груша", "фіга"];

Console.WriteLine(string.Join(", ", words.OrderBy(w => w.Length).ThenBy(w => w)));
Console.WriteLine(string.Join(", ", words.OrderBy(w => w.Length).OrderBy(w => w)));
