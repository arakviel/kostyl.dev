// SafeHandle: обгортка дескриптора з готовими Dispose і фіналізатором
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

string path = Path.Combine(Directory.CreateTempSubdirectory().FullName, "data.bin");
SafeFileHandle file = File.OpenHandle(path, FileMode.Create, FileAccess.Write);

using (file)
{
    RandomAccess.Write(file, "привіт"u8, fileOffset: 0);
    Console.WriteLine($"IsInvalid {file.IsInvalid}, IsClosed {file.IsClosed}");
}

Console.WriteLine($"IsClosed {file.IsClosed}, у файлі {new FileInfo(path).Length} байтів");

using (MemoryHandle memory = new(256))
{
    Console.WriteLine($"пам'ять виділено: {!memory.IsInvalid}");
}

class MemoryHandle : SafeHandle
{
    public MemoryHandle(int size)
        : base(invalidHandleValue: IntPtr.Zero, ownsHandle: true)
    {
        SetHandle(Marshal.AllocHGlobal(size));
    }

    public override bool IsInvalid => handle == IntPtr.Zero;

    protected override bool ReleaseHandle()
    {
        Marshal.FreeHGlobal(handle);
        Console.WriteLine("пам'ять звільнено");
        return true;
    }
}
