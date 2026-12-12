// Що лишається від partial-частин і Deconstruct після компіляції
Parcel parcel = new Parcel();
var (width, height) = parcel;
parcel.Send();
Console.WriteLine($"{width} x {height}");

partial class Parcel
{
    partial void BeforeSend();
    partial void AfterSend();

    public void Send()
    {
        BeforeSend();
        AfterSend();
    }
}

partial class Parcel
{
    partial void AfterSend() => Console.WriteLine("відправлено");

    public void Deconstruct(out int width, out int height) => (width, height) = (20, 10);
}
