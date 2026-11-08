using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace VpBridge;

[Guid("00000000-0000-0000-C000-000000000046")]
public interface IUnknown;

public static class IUnknownExtensions
{
    /// <summary>
    /// When <see cref="IUnknown"/> is a native object, calls QueryInterface. Otherwise, casts it.
    /// </summary>
    public static ComRef<T> QueryInterface<T>(this IUnknown self)
        where T : class, IUnknown
    {
        return self is NativeIUnknown n
            ? n.QueryInterface<T>()
            : ComRef.Retain((T)self);
    }

    /// <summary>
    /// When <see cref="IUnknown"/> is a native object, calls QueryInterface. Otherwise, tries to cast it.
    /// </summary>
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
    public static bool IsSameRef(this IUnknown? self, IUnknown? other)
    {
        return self == other ||
            self is NativeIUnknown nativeSelf &&
            other is NativeIUnknown nativeOther &&
            nativeSelf.IsSameRef(nativeOther);
    }
}
