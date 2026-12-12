// CS0260: якщо клас розділено, partial має бути в кожній частині
class Account
{
    public void Deposit() { }
}

partial class Account
{
    public void Print() { }
}
