// CS0102: індексатор у метаданих називається Item і конфліктує з членом Item
class Order
{
    public string Item { get; set; } = "";

    public string this[int index] => Item;
}
