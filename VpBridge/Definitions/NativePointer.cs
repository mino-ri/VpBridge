using System.Runtime.CompilerServices;

namespace VpBridge;

/// <summary>
/// Represents a nullable read/write pointer to unmanaged memory or to pinned managed memory.
/// </summary>
/// <typeparam name="T">Pointer type.</typeparam>
public unsafe readonly ref struct NullableRef<T>
    where T : unmanaged, allows ref struct
{
    internal readonly T* _ptr;

    /// <summary>
    /// Creates from a native pointer.
    /// </summary>
    /// <param name="ptr">A native pointer. May be null.</param>
    public NullableRef(T* ptr)
    {
        _ptr = ptr;
    }

    /// <summary>
    /// Creates from a managed reference.
    /// </summary>
    /// <param name="value">A reference to a local variable or to pinned memory. The referenced memory must not be moved by the garbage collector while this is in use.</param>
    public NullableRef(ref T value)
    {
        _ptr = (T*)Unsafe.AsPointer(ref value);
    }

    /// <summary>
    /// Returns the reference represented by this.
    /// Check <see cref="IsNull"/> before accessing it.
    /// </summary>
    public readonly ref T Value => ref Unsafe.AsRef<T>(_ptr);

    /// <summary>
    /// Returns whether this is null.
    /// </summary>
    public bool IsNull => _ptr == null;

    /// <summary>
    /// Reads the value referenced by this.
    /// </summary>
    /// <param name="value">When this method returns, contains the value this refers to, if it is not null; otherwise, the default value.</param>
    /// <returns><see langword="true"/> if this is not null; otherwise, <see langword="false"/>.</returns>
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
    /// <returns><see langword="true"/> if this is not null and the value was written; otherwise, <see langword="false"/>.</returns>
    public bool TrySetValue(in T value)
    {
        if (IsNull) return false;

        *_ptr = value;
        return true;
    }

    /// <summary>
    /// Converts to a read-only pointer.
    /// </summary>
    /// <returns>A <see cref="NullableIn{T}"/> that refers to the same location.</returns>
    public readonly NullableIn<T> AsReadOnly() => new(_ptr);
}

/// <summary>
/// Represents a nullable read-only pointer to unmanaged memory or to pinned managed memory.
/// </summary>
/// <typeparam name="T">Pointer type.</typeparam>
public unsafe readonly ref struct NullableIn<T>
    where T : unmanaged, allows ref struct
{
    private readonly T* _ptr;

    /// <summary>
    /// Creates from a native pointer.
    /// </summary>
    /// <param name="ptr">A native pointer. May be null.</param>
    public NullableIn(T* ptr)
    {
        _ptr = ptr;
    }

    /// <summary>
    /// Creates from a managed reference.
    /// </summary>
    /// <param name="value">A reference to a local variable or to pinned memory. The referenced memory must not be moved by the garbage collector while this is in use.</param>
    public NullableIn(in T value)
    {
        _ptr = (T*)Unsafe.AsPointer(in value);
    }

    /// <summary>
    /// Returns whether this is null.
    /// </summary>
    public bool IsNull => _ptr == null;

    /// <summary>
    /// Reads the value referenced by this.
    /// </summary>
    /// <param name="value">When this method returns, contains the value this refers to, if it is not null; otherwise, the default value.</param>
    /// <returns><see langword="true"/> if this is not null; otherwise, <see langword="false"/>.</returns>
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
    /// Returns the read-only reference represented by this.
    /// Check <see cref="IsNull"/> before accessing it.
    /// </summary>
    public readonly ref readonly T Value => ref Unsafe.AsRef<T>(_ptr);
}
