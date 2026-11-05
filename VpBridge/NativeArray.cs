using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VpBridge;

/// <summary>
/// Represents read/write array to unmanaged memory directly.
/// Used to avoid the value copying that occurs during standard marshaling.
/// </summary>
/// <typeparam name="T">Element Type.</typeparam>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe readonly struct NativeArray<T>
    where T : unmanaged
{
    internal readonly uint _count;
    internal readonly T* _first;

    internal NativeArray(T* first, uint count)
    {
        _count = count;
        _first = first;
    }

    internal NativeArray(uint count)
    {
        _count = count;
        _first = (T*)NativeMemory.Alloc((nuint)(sizeof(T) * count));
    }

    public ref T this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, _count, nameof(index));
            return ref Unsafe.AsRef<T>(&_first[index]);
        }
    }

    public int Count => (int)_count;

    /// <summary>
    /// Allocates new zero-initialized native memory block and returns a pointer to it.
    /// </summary>
    public static NativeArray<T> Alloc(uint count) => new(count);

    /// <summary>
    /// Release the allocated native memory.
    /// Only call this if it was obtained by calling <see cref="Alloc"/>.
    /// </summary>
    public void Free()
    {
        NativeMemory.Free(_first);
    }

    /// <summary>
    /// Converts to a span.
    /// </summary>
    public readonly Span<T> AsSpan() => new(_first, checked((int)_count));

    /// <summary>
    /// Converts to a read-only.
    /// </summary>
    public readonly ReadOnlyNativeArray<T> AsReadOnly() => new(_first, _count);
}


/// <summary>
/// Represents read/write array to unmanaged memory directly.
/// Used to avoid the value copying that occurs during standard marshaling.
/// </summary>
/// <typeparam name="T">Element Type.</typeparam>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe readonly ref struct NativeRefArray<T>
    where T : unmanaged, allows ref struct
{
    internal readonly uint _count;
    internal readonly T* _first;

    internal NativeRefArray(T* first, uint count)
    {
        _count = count;
        _first = first;
    }

    internal NativeRefArray(uint count)
    {
        _count = count;
        _first = (T*)NativeMemory.Alloc((nuint)(sizeof(T) * count));
    }

    public ref T this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, _count, nameof(index));
            return ref Unsafe.AsRef<T>(&_first[index]);
        }
    }

    public int Count => (int)_count;

    /// <summary>
    /// Allocates new zero-initialized native memory block and returns a pointer to it.
    /// </summary>
    public static NativeRefArray<T> Alloc(uint count) => new(count);

    /// <summary>
    /// Release the allocated native memory.
    /// Only call this if it was obtained by calling <see cref="Alloc"/>.
    /// </summary>
    public void Free()
    {
        NativeMemory.Free(_first);
    }

    public ref struct Enumerator(NativeRefArray<T> parent)
    {
        private readonly NativeRefArray<T> _parent = parent;
        private int _index = -1;

        public readonly T Current => _parent[_index];

        public bool MoveNext()
        {
            if (_index >= _parent._count) return false;
            _index++;
            return true;
        }

        public void Reset()
        {
            _index = -1;
        }
    }
}

/// <summary>
/// Represents read-only array to unmanaged memory directly.
/// Used to avoid the value copying that occurs during standard marshaling.
/// </summary>
/// <typeparam name="T">Element Type.</typeparam>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe readonly struct ReadOnlyNativeArray<T>
    where T : unmanaged
{
    private readonly uint _count;
    private readonly T* _first;

    internal ReadOnlyNativeArray(T* first, uint count)
    {
        _first = first;
        _count = count;
    }

    public ref readonly T this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, _count, nameof(index));
            return ref Unsafe.AsRef<T>(&_first[index]);
        }
    }

    public int Count => (int)_count;

    /// <summary>
    /// Converts to a span.
    /// </summary>
    public readonly ReadOnlySpan<T> AsSpan() => new(_first, checked((int)_count));
}
