using System.Runtime.CompilerServices;

namespace VpBridge.Interop;

internal static class PointerMarshaller<T>
    where T : struct, allows ref struct
{
    public static T ToManaged(nint native) => Unsafe.As<nint, T>(ref native);

    public static nint ToNative(T managed) => Unsafe.As<T, nint>(ref managed);
}
