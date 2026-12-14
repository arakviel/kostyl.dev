// UnsafeAccessor: доступ до приватного члена без рефлексії
using System.Runtime.CompilerServices;

Safe safe = new();

ref int code = ref Accessors.Code(safe);
Console.WriteLine(code);

code = 1234;
Console.WriteLine(Accessors.Open(safe, 1234));

class Safe
{
    private int _code = 42;

    private bool Open(int code) => code == _code;
}

static class Accessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_code")]
    public static extern ref int Code(Safe safe);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Open")]
    public static extern bool Open(Safe safe, int code);
}
