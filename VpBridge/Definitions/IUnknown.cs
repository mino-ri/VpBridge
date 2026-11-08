using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace VpBridge;

/// <summary>
/// The base interface of all COM interfaces (<c>FUnknown</c>).
/// Reference counting and interface querying are handled by the interop layer.
/// </summary>
[Guid("00000000-0000-0000-C000-000000000046")]
public interface IUnknown;

/// <summary>
/// Provides extension methods for <see cref="IUnknown"/>.
/// </summary>
public static class IUnknownExtensions
{
    /// <summary>
    /// When <paramref name="self"/> is a native object, calls QueryInterface. Otherwise, casts it.
    /// </summary>
    /// <typeparam name="T">The interface type to obtain.</typeparam>
    /// <param name="self">The object to query.</param>
    /// <returns>A reference to the obtained interface. Make sure to dispose it.</returns>
    /// <exception cref="InvalidCastException"><paramref name="self"/> does not support <typeparamref name="T"/>.</exception>
    public static ComRef<T> QueryInterface<T>(this IUnknown self)
        where T : class, IUnknown
    {
        return self is NativeIUnknown n
            ? n.QueryInterface<T>()
            : ComRef.Retain((T)self);
    }

    /// <summary>
    /// When <paramref name="self"/> is a native object, calls QueryInterface. Otherwise, tries to cast it.
    /// </summary>
    /// <typeparam name="T">The interface type to obtain.</typeparam>
    /// <param name="self">The object to query.</param>
    /// <param name="result">When this method returns <see langword="true"/>, contains a reference to the obtained interface. Make sure to dispose it.</param>
    /// <returns><see langword="true"/> if <paramref name="self"/> supports <typeparamref name="T"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryQueryInterface<T>(this IUnknown self, [NotNullWhen(true)] out ComRef<T>? result)
        where T : class, IUnknown
    {
        if (self is NativeIUnknown n)
        {
            return n.TryQueryInterface<T>(out result);
        }

        result = ComRef.Retain(self as T);
        return result is not null;
    }

    /// <summary>
    /// Determines whether the references to two objects are equal.
    /// Note that even if the addresses of the native objects are identical, the references to the managed objects may differ.
    /// Use this function to compare two objects that might be native objects.
    /// </summary>
    /// <param name="self">The first object to compare.</param>
    /// <param name="other">The second object to compare.</param>
    /// <returns><see langword="true"/> if both refer to the same object; otherwise, <see langword="false"/>.</returns>
    public static bool IsSameRef(this IUnknown? self, IUnknown? other)
    {
        return self == other ||
            self is NativeIUnknown nativeSelf &&
            other is NativeIUnknown nativeOther &&
            nativeSelf.IsSameRef(nativeOther);
    }
}
