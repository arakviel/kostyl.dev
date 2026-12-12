// Вбудоване склеювання рядків перемагає; один операнд має бути розширюваним типом
List<string> names = ["Олена"];
names += "Павло";

static class Operators
{
    extension<T>(List<T> list)
    {
        public void operator +=(T item) => list.Add(item);
    }
}
