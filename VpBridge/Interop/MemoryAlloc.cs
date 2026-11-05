using System.Runtime.InteropServices;

namespace VpBridge.Interop;

internal unsafe readonly ref struct MemoryAlloc<T>(T* value, int size, bool allocated)
    where T : unmanaged
{
    public readonly T* Value = value;
    public readonly int Size = size;
    public readonly bool Allocated = allocated;
    public readonly Span<T> AsSpan() => new(Value, Size);

    public void Dispose()
    {
        if (Value != null && Allocated)
        {
            NativeMemory.Free(Value);
        }
    }
}
