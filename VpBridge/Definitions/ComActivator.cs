using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using VpBridge.Interop;

namespace VpBridge;

/// <summary>
/// Provides helper methods for obtaining interface identifiers and creating COM object instances.
/// </summary>
public static class ComActivator
{
    /// <summary>
    /// Gets the interface identifier (IID) of the COM interface <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">A COM interface type.</typeparam>
    /// <returns>A read-only reference to the interface identifier.</returns>
    public static unsafe ref readonly Guid GetIid<T>()
        where T : class, IUnknown
    {
        return ref Unsafe.AsRef<Guid>(ComObjectMarshaller.GetIid<T>());
    }

    /// <summary>
    /// Creates an instance whose class identifier equals the IID of <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The interface type to obtain.</typeparam>
    /// <param name="factory">The factory that creates the instance.</param>
    /// <param name="obj">When this method returns <see langword="true"/>, contains a reference to the created instance. Make sure to dispose it.</param>
    /// <returns><see langword="true"/> if the instance was created; otherwise, <see langword="false"/>.</returns>
    public static bool CreateInstance<T>(this IPluginFactory factory, [NotNullWhen(true)] out ComRef<T>? obj)
        where T : class, IUnknown
    {
        return factory.CreateInstance<T>(in GetIid<T>(), out obj);
    }

    /// <summary>
    /// Creates an instance of the specified class and obtains the interface <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The interface type to obtain.</typeparam>
    /// <param name="factory">The factory that creates the instance.</param>
    /// <param name="cid">The class identifier of the instance to create.</param>
    /// <param name="obj">When this method returns <see langword="true"/>, contains a reference to the created instance. Make sure to dispose it.</param>
    /// <returns><see langword="true"/> if the instance was created; otherwise, <see langword="false"/>.</returns>
    public static bool CreateInstance<T>(this IPluginFactory factory, in Guid cid, [NotNullWhen(true)] out ComRef<T>? obj)
        where T : class, IUnknown
    {
        var result = factory.CreateInstance(in cid, in GetIid<T>(), out var native);
        if (result.IsSuccess && native != 0)
        {
            obj = ComObjectMarshaller.ToManagedOut<T>(native)!;
            return true;
        }
        else
        {
            obj = default;
            return false;
        }
    }

    /// <summary>
    /// Creates a host-provided instance whose class identifier equals the IID of <typeparamref name="T"/>
    /// (for example, <see cref="IMessage"/>).
    /// </summary>
    /// <typeparam name="T">The interface type to obtain.</typeparam>
    /// <param name="host">The host application that creates the instance.</param>
    /// <param name="obj">When this method returns <see langword="true"/>, contains a reference to the created instance. Make sure to dispose it.</param>
    /// <returns><see langword="true"/> if the instance was created; otherwise, <see langword="false"/>.</returns>
    public static bool CreateInstance<T>(this IHostApplication host, [NotNullWhen(true)] out ComRef<T>? obj)
        where T : class, IUnknown
    {
        return host.CreateInstance<T>(in GetIid<T>(), out obj);
    }

    /// <summary>
    /// Creates a host-provided instance of the specified class and obtains the interface <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The interface type to obtain.</typeparam>
    /// <param name="host">The host application that creates the instance.</param>
    /// <param name="cid">The class identifier of the instance to create.</param>
    /// <param name="obj">When this method returns <see langword="true"/>, contains a reference to the created instance. Make sure to dispose it.</param>
    /// <returns><see langword="true"/> if the instance was created; otherwise, <see langword="false"/>.</returns>
    public static bool CreateInstance<T>(this IHostApplication host, in Guid cid, [NotNullWhen(true)] out ComRef<T>? obj)
        where T : class, IUnknown
    {
        var result = host.CreateInstance(in cid, in GetIid<T>(), out var native);
        if (result.IsSuccess && native != 0)
        {
            obj = ComObjectMarshaller.ToManagedOut<T>(native)!;
            return true;
        }
        else
        {
            obj = default;
            return false;
        }
    }

    /// <summary>
    /// Converts a COM object into a native interface pointer for the specified interface.
    /// </summary>
    /// <typeparam name="T">The type of the COM object.</typeparam>
    /// <param name="iid">The interface identifier of the native pointer to obtain.</param>
    /// <param name="obj">The COM object to convert.</param>
    /// <returns>A native interface pointer, or 0 if <paramref name="obj"/> is <see langword="null"/>.</returns>
    public static unsafe nint CastForNative<T>(in Guid iid, ComRef<T>? obj)
        where T : class, IUnknown
    {
        if (obj is null) return 0;

        fixed (Guid* pIid = &iid)
        {
            return ComObjectMarshaller.ToNativeOut(obj, pIid);
        }
    }
}
