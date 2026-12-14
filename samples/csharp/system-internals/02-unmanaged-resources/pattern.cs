// Повний Dispose pattern: клас володіє некерованою пам'яттю
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using (NativeBuffer buffer = new(1024))
{
    buffer.Write(0, 42);
    Console.WriteLine($"прочитано: {buffer.Read(0)}");
}

Forget();
GC.Collect();
GC.WaitForPendingFinalizers();

[MethodImpl(MethodImplOptions.NoInlining)]
static void Forget()
{
    _ = new NativeBuffer(2048);
}

class NativeBuffer : IDisposable
{
    private readonly int _size;
    private IntPtr _memory;

    public NativeBuffer(int size)
    {
        _size = size;
        _memory = Marshal.AllocHGlobal(size);
        Console.WriteLine($"виділено {size} байтів");
    }

    public void Write(int offset, byte value) => Marshal.WriteByte(_memory, offset, value);

    public byte Read(int offset) => Marshal.ReadByte(_memory, offset);

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_memory == IntPtr.Zero)
        {
            return;
        }

        // тут, лише коли disposing == true, звільняють керовані поля з IDisposable
        Marshal.FreeHGlobal(_memory);
        _memory = IntPtr.Zero;
        Console.WriteLine($"звільнено {_size} байтів: {(disposing ? "Dispose" : "фіналізатор")}");
    }

    ~NativeBuffer() => Dispose(disposing: false);
}
