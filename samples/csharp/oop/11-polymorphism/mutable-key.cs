// Зміна поля, з якого рахують хеш-код, «губить» об'єкт у множині
Login login = new Login { Value = "olena" };
HashSet<Login> logins = [login];

Console.WriteLine($"Contains до зміни:    {logins.Contains(login)}");

login.Value = "olena.k";

Console.WriteLine($"Contains після зміни: {logins.Contains(login)}");
Console.WriteLine($"Count:                {logins.Count}");

class Login
{
    public required string Value { get; set; }

    public override bool Equals(object? obj) => obj is Login other && Value == other.Value;

    public override int GetHashCode() => Value.GetHashCode();
}
