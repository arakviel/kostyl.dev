// Усі літери речення без повторів, за абеткою
string text = "Мама мила раму";

IEnumerable<char> letters = text
    .Split(' ')
    .SelectMany(word => word.ToLower())
    .Distinct()
    .Order();

Console.WriteLine(string.Join(" ", letters));
