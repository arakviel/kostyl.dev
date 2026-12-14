// Рівень 4. Масив цілих у некерованій пам'яті
using System.Runtime.InteropServices;

NativeArray array = new(5);

for (int i = 0; i < array.Length; i++)
{
    array[i] = i * i;
}

int sum = 0;

for (int i = 0; i < array.Length; i++)
{
    sum += array[i];
}

Console.WriteLine($"сума квадратів: {sum}");

try
{
    array[5] = 1;
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("індекс поза межами");
}

array.Dispose();

try
{
    Console.WriteLine(array[0]);
}
catch (ObjectDisposedException)
{
    Console.WriteLine("масив уже звільнено");
}

sealed class NativeArray(int length) : IDisposable
{
    private readonly Block _memory = new(length * sizeof(int));

    public int Length => length;

    public int this[int index]
    {
        get => Marshal.ReadInt32(Address(index));
        set => Marshal.WriteInt32(Address(index), value);
    }

    private IntPtr Address(int index)
    {
        ObjectDisposedException.ThrowIf(_memory.IsClosed, this);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, length);
        return _memory.DangerousGetHandle() + index * sizeof(int);
    }

    public void Dispose() => _memory.Dispose();

    private sealed class Block : SafeHandle
    {
        public Block(int bytes)
            : base(IntPtr.Zero, ownsHandle: true)
        {
            SetHandle(Marshal.AllocHGlobal(bytes));
        }

        public override bool IsInvalid => handle == IntPtr.Zero;

        protected override bool ReleaseHandle()
        {
            Marshal.FreeHGlobal(handle);
            return true;
        }
    }
}
