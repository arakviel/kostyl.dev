// [Flags]: одне значення тримає кілька прапорців, по біту на кожен
Access access = Access.Read | Access.Write;
Console.WriteLine($"{access} = {(int)access}");
Console.WriteLine(access.HasFlag(Access.Write));
Console.WriteLine((access & Access.Delete) != 0);

access |= Access.Delete;
Console.WriteLine(access);

access &= ~Access.Write;
Console.WriteLine(access);

access ^= Access.Read;
Console.WriteLine(access);

Console.WriteLine(Side.Left | Side.Right);

[Flags]
enum Access
{
    None = 0,
    Read = 1,
    Write = 2,
    Delete = 4,
    All = Read | Write | Delete
}

enum Side
{
    Left = 1,
    Right = 2
}
