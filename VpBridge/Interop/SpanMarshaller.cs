using System.Runtime.CompilerServices;

namespace VpBridge.Interop;

internal static unsafe class SpanSizeMarshaller<T>
    where T : unmanaged
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint GetNativeCount(Span<T> managed) => (uint)(managed.Length * sizeof(T));

    public static T* ToNativeOut(Span<T> managed, ManagedComWrapper wrapper)
    {
        if (managed.IsEmpty) return null;

        if (wrapper.GetOrAllocateMemory(ManagedComWrapper.AllocateType.Span, Guid.NewGuid().ToString(), (nuint)(managed.Length * sizeof(T)), out var pointer))
        {
            var span = new Span<T>((void*)pointer, managed.Length);
            managed.CopyTo(span);
        }

        return (T*)pointer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<T> ToManaged(T* pointer, uint count) => new(pointer, (int)count / sizeof(T));
}

internal static unsafe class ReadOnlySpanSizeMarshaller<T>
    where T : unmanaged
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint GetNativeCount(ReadOnlySpan<T> managed) => (uint)(managed.Length * sizeof(T));

    public static T* ToNativeOut(ReadOnlySpan<T> managed, ManagedComWrapper wrapper)
    {
        if (managed.IsEmpty) return null;

        if (wrapper.GetOrAllocateMemory(ManagedComWrapper.AllocateType.Span, Guid.NewGuid().ToString(), (nuint)(managed.Length * sizeof(T)), out var pointer))
        {
            var span = new Span<T>((void*)pointer, managed.Length);
            managed.CopyTo(span);
        }

        return (T*)pointer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<T> ToManaged(T* pointer, uint count) => new(pointer, (int)count / sizeof(T));
}

internal static unsafe class SpanCountMarshaller<T>
    where T : unmanaged
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint GetNativeCount(Span<T> managed) => (uint)managed.Length;

    public static T* ToNativeOut(Span<T> managed, ManagedComWrapper wrapper)
    {
        if (managed.IsEmpty) return null;

        if (wrapper.GetOrAllocateMemory(ManagedComWrapper.AllocateType.Span, Guid.NewGuid().ToString(), (nuint)(managed.Length * sizeof(T)), out var pointer))
        {
            var span = new Span<T>((void*)pointer, managed.Length);
            managed.CopyTo(span);
        }

        return (T*)pointer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<T> ToManaged(T* pointer, uint count) => new(pointer, (int)count);
}

internal static unsafe class ReadOnlySpanCountMarshaller<T>
    where T : unmanaged
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint GetNativeCount(ReadOnlySpan<T> managed) => (uint)managed.Length;

    public static T* ToNativeOut(ReadOnlySpan<T> managed, ManagedComWrapper wrapper)
    {
        if (managed.IsEmpty) return null;

        if (wrapper.GetOrAllocateMemory(ManagedComWrapper.AllocateType.Span, Guid.NewGuid().ToString(), (nuint)(managed.Length * sizeof(T)), out var pointer))
        {
            var span = new Span<T>((void*)pointer, managed.Length);
            managed.CopyTo(span);
        }

        return (T*)pointer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<T> ToManaged(T* pointer, uint count) => new(pointer, (int)count);
}
