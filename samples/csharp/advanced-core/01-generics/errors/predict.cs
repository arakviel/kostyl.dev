// Які з присвоєнь компілюються?
IEnumerable<object> first = new List<string>();
IEnumerable<object> second = new List<int>();
List<object> third = new List<string>();
object[] fourth = new string[1];
IComparer<string> fifth = new ByText();
IReadOnlyList<object> sixth = new List<string>();

class ByText : IComparer<object>
{
    public int Compare(object? left, object? right) => 0;
}
