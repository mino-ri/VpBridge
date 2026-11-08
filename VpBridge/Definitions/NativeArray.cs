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

    /// <summary>
    /// Gets a reference to the element at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the element.</param>
    /// <returns>A reference to the element.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is out of range.</exception>
    public ref T this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, _count, nameof(index));
            return ref Unsafe.AsRef<T>(&_first[index]);
        }
    }

    /// <summary>
    /// Gets the number of elements.
    /// </summary>
    public int Count => (int)_count;

    /// <summary>
    /// Allocates a new native memory block for the specified number of elements.
    /// The memory is not initialized.
    /// </summary>
    /// <param name="count">The number of elements.</param>
    /// <returns>A new <see cref="NativeArray{T}"/> that refers to the allocated memory.</returns>
    public static NativeArray<T> Alloc(uint count) => new(count);

    /// <summary>
    /// Releases the allocated native memory.
    /// Only call this if it was obtained by calling <see cref="Alloc"/>.
    /// </summary>
    public void Free()
    {
        NativeMemory.Free(_first);
    }

    /// <summary>
    /// Converts to a span.
    /// </summary>
    /// <returns>A span over the elements.</returns>
    public readonly Span<T> AsSpan() => new(_first, checked((int)_count));
}


/// <summary>
/// Represents read/write array to unmanaged memory directly.
/// Used to avoid the value copying that occurs during standard marshaling.
/// Unlike <see cref="NativeArray{T}"/>, the element type can be a ref struct.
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

    /// <summary>
    /// Gets a reference to the element at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the element.</param>
    /// <returns>A reference to the element.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is out of range.</exception>
    public ref T this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, _count, nameof(index));
            return ref Unsafe.AsRef<T>(&_first[index]);
        }
    }

    /// <summary>
    /// Gets the number of elements.
    /// </summary>
    public int Count => (int)_count;

    /// <summary>
    /// Allocates a new native memory block for the specified number of elements.
    /// The memory is not initialized.
    /// </summary>
    /// <param name="count">The number of elements.</param>
    /// <returns>A new <see cref="NativeRefArray{T}"/> that refers to the allocated memory.</returns>
    public static NativeRefArray<T> Alloc(uint count) => new(count);

    /// <summary>
    /// Releases the allocated native memory.
    /// Only call this if it was obtained by calling <see cref="Alloc"/>.
    /// </summary>
    public void Free()
    {
        NativeMemory.Free(_first);
    }

    /// <summary>
    /// Enumerates the elements of <see cref="NativeRefArray{T}"/>.
    /// </summary>
    /// <param name="parent">The array to enumerate.</param>
    public ref struct Enumerator(NativeRefArray<T> parent)
    {
        private readonly NativeRefArray<T> _parent = parent;
        private int _index = -1;

        /// <summary>
        /// Gets the element at the current position of the enumerator.
        /// </summary>
        public readonly T Current => _parent[_index];

        /// <summary>
        /// Advances the enumerator to the next element.
        /// </summary>
        /// <returns><see langword="true"/> if the enumerator was successfully advanced; <see langword="false"/> if the enumerator has passed the end.</returns>
        public bool MoveNext()
        {
            if (_index + 1 >= _parent._count) return false;
            _index++;
            return true;
        }

        /// <summary>
        /// Sets the enumerator to its initial position, which is before the first element.
        /// </summary>
        public void Reset()
        {
            _index = -1;
        }
    }
}
