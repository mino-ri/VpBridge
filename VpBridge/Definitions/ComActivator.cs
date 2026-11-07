using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using VpBridge.Interop;

namespace VpBridge;

public static class ComActivator
{
    public static unsafe ref readonly Guid GetIid<T>()
        where T : class, IUnknown
    {
        return ref Unsafe.AsRef<Guid>(ComObjectMarshaller.GetIid<T>());
    }

    public static bool CreateInstance<T>(this IPluginFactory factory, [NotNullWhen(true)] out ComRef<T>? obj)
        where T : class, IUnknown
    {
        return factory.CreateInstance<T>(in GetIid<T>(), out obj);
    }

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

    public static bool CreateInstance<T>(this IHostApplication host, [NotNullWhen(true)] out ComRef<T>? obj)
        where T : class, IUnknown
    {
        return host.CreateInstance<T>(in GetIid<T>(), out obj);
    }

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
