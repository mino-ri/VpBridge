using System.Runtime.CompilerServices;

namespace VpBridge.Interop;

public static class BoolMarshaller
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static byte ToNative(bool managed) => (byte)(managed ? 1 : 0);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ToManaged(byte native) => native != 0;
}
