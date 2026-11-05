using System.Runtime.CompilerServices;

namespace VpBridge.Interop;

internal static class FuidMarshaller
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Fuid ToNative(Guid managed) => new(managed);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Guid ToManaged(Fuid native) => native.Guid;
}
