// Колекція, яка повідомляє про свої зміни
using System.Collections.ObjectModel;
using System.Collections.Specialized;

ObservableCollection<string> cart = new ObservableCollection<string>();
cart.CollectionChanged += Report.Changed;

cart.Add("хліб");
cart.Add("сир");
cart.RemoveAt(0);
cart.Clear();

static class Report
{
    public static void Changed(object? sender, NotifyCollectionChangedEventArgs e) =>
        Console.WriteLine($"{e.Action,-6} додано: {e.NewItems?.Count ?? 0}, прибрано: {e.OldItems?.Count ?? 0}");
}
