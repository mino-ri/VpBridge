using System.Runtime.CompilerServices;

namespace VpBridge;

/// <summary>
/// Represents nullable read/write pointer to unmanaged memory directly or wraped managed memory.
/// </summary>
/// <typeparam name="T">Pointer type.</typeparam>
public unsafe readonly ref struct NullableRef<T>
    where T : unmanaged
{
    internal readonly T* _ptr;

    /// <summary>
    /// Create from a native pointer.
    /// </summary>
    /// <param name="ptr">A native pointer.</param>
    public NullableRef(T* ptr)
    {
        _ptr = ptr;
    }

    /// <summary>
    /// Create from a managed ref.
    /// </summary>
    /// <param name="value">A local or fixed ref value.</param>
    public NullableRef(ref T value)
    {
        _ptr = (T*)Unsafe.AsPointer(ref value);
    }

    /// <summary>
    /// Returns a reference represented by this.
    /// </summary>
    public readonly ref T Value => ref Unsafe.AsRef<T>(_ptr);

    /// <summary>
    /// Returns whether this is null.
    /// </summary>
    public bool IsNull => _ptr == null;

    /// <summary>
    /// Returns a reference represented by this.
    /// </summary>
    /// <param name="value">When this method returns, contains the value this refers to, if it is not null; otherwise, the default value.</param>
    /// <returns><see cref="true"/> if this is not null, otherwise <see cref="false"/>.</returns>
    public bool TryGetValue(out T value)
    {
        if (IsNull)
        {
            value = default;
            return false;
        }

        value = *_ptr;
        return true;
    }

    /// <summary>
    /// Writes a value to the location referenced by this.
    /// </summary>
    /// <param name="value">The value to be written.</param>
    /// <returns><see cref="true"/> if this is not null, otherwise <see cref="false"/>.</returns>
    public bool TrySetValue(in T value)
    {
        if (IsNull) return false;

        *_ptr = value;
        return true;
    }

    /// <summary>
    /// Converts to a read-only.
    /// </summary>
    public readonly NullableIn<T> AsReadOnly() => new(_ptr);
}

/// <summary>
/// Represents nullable read-only pointer to unmanaged memory directly or wraped managed memory.
/// </summary>
/// <typeparam name="T">Pointer type.</typeparam>
public unsafe readonly ref struct NullableIn<T>
    where T : unmanaged
{
    private readonly T* _ptr;

    /// <summary>
    /// Create from a native pointer.
    /// </summary>
    /// <param name="ptr">A native pointer.</param>
    public NullableIn(T* ptr)
    {
        _ptr = ptr;
    }

    /// <summary>
    /// Create from a managed ref.
    /// </summary>
    /// <param name="value">A local or fixed ref value.</param>
    public NullableIn(in T value)
    {
        _ptr = (T*)Unsafe.AsPointer(in value);
    }

    /// <summary>
    /// Returns whether this is null.
    /// </summary>
    public bool IsNull => _ptr == null;

    /// <summary>
    /// Returns a reference represented by this.
    /// </summary>
    /// <param name="value">When this method returns, contains the value this refers to, if it is not null; otherwise, the default value.</param>
    /// <returns><see cref="true"/> if this is not null, otherwise <see cref="false"/>.</returns>
    public bool TryGetValue(out T value)
    {
        if (IsNull)
        {
            value = default;
            return false;
        }

        value = *_ptr;
        return true;
    }

    /// <summary>
    /// Returns a read-only reference represented by this.
    /// </summary>
    public readonly ref readonly T Value => ref Unsafe.AsRef<T>(_ptr);
}
