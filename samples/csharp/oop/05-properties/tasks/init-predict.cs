// «Спробуйте: що не скомпілюється»
User user = new User { Name = "Олена" };
user.Name = "Ірина";
user.Email = "olena@example.com";
user.Visits = 10;
user.Visit();
Console.WriteLine(user.Visits);

class User
{
    public required string Name { get; init; }
    public string Email { get; set; } = "";
    public int Visits { get; private set; }

    public void Visit()
    {
        Visits++;
    }
}
