// Розв'язок «Спробуйте: required»
Report report = new Report
{
    title = "Квартальний звіт",
    author = "Олена",
};
Console.WriteLine(report.Describe());

Report landscape = new Report
{
    title = "Презентація",
    author = "Тарас",
    pages = 24,
    landscape = true,
};
Console.WriteLine(landscape.Describe());

class Report
{
    public required string title;
    public required string author;
    public int pages = 1;
    public bool landscape;

    public string Describe()
    {
        return $"«{title}», {author}, {pages} с., {(landscape ? "альбомна" : "книжкова")}";
    }
}
