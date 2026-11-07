using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace VpBridge.Interop;

internal unsafe static class Utf8Marshaller
{
    public static MemoryAlloc<byte> ToNativeIn(string? managed, Span<byte> buffer)
    {
        if (managed is null) return default;

        var byteCount = Encoding.UTF8.GetByteCount(managed) + 1;
        bool allocated;
        byte* nativePtr;

        if (byteCount <= buffer.Length)
        {
            allocated = false;
            nativePtr = (byte*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(buffer));
        }
        else
        {
            allocated = true;
            nativePtr = (byte*)NativeMemory.Alloc((nuint)byteCount);
        }

        var memoryAlloc = new MemoryAlloc<byte>(nativePtr, byteCount, allocated);
        try
        {
            var span = memoryAlloc.AsSpan();
            Encoding.UTF8.GetBytes(managed, span);
            span[^1] = 0;
            return memoryAlloc;
        }
        catch
        {
            memoryAlloc.Dispose();
            throw;
        }
    }

    public static byte* ToNativeOut(string? managed, ManagedComWrapper wrapper)
    {
        if (managed is null) return null;

        var byteCount = Encoding.UTF8.GetByteCount(managed) + 1;
        if (wrapper.GetOrAllocateMemory(ManagedComWrapper.AllocateType.Utf8, managed, (nuint)byteCount, out var pointer))
        {
            var span = new Span<byte>((void*)pointer, byteCount);
            Encoding.UTF8.GetBytes(managed, span);
            span[^1] = 0;
        }

        return (byte*)pointer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string? ToManaged(byte* native) => Marshal.PtrToStringUTF8((nint)native);
}

internal unsafe static class UnicodeMarshaller
{
    public static char* ToNativeOut(string? managed, ManagedComWrapper wrapper)
    {
        if (managed is null) return null;

        var byteCount = Encoding.Unicode.GetByteCount(managed) + 2;
        if (wrapper.GetOrAllocateMemory(ManagedComWrapper.AllocateType.Unicode, managed, (nuint)byteCount, out var pointer))
        {
            var span = new Span<byte>((void*)pointer, byteCount);
            Encoding.Unicode.GetBytes(managed, span);
            span[^2] = 0;
            span[^1] = 0;
        }

        return (char*)pointer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string? ToManaged(char* native) => native == null ? null : new string(native);
}

internal static class String128Marshaller
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToManaged(in String128 native) => native;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static String128 ToNative(string managed)
    {
        String128 native = default;
        native.CopyFrom(managed);
        return native;
    }
}
