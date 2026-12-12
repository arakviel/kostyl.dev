// CS1503: без Count чи Length компілятор не знає, звідки рахувати з кінця
Journal journal = new Journal();
Console.WriteLine(journal[^1]);

class Journal
{
    public string this[int index] => "запис";
}
