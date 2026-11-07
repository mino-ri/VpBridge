using System.Runtime.InteropServices;

namespace VpBridge;

public enum FVariantType : ushort
{
    Empty = 0,
    Integer = 1 << 0,
    Float = 1 << 1,
    String8 = 1 << 2,
    Object = 1 << 3,
    Owner = 1 << 4,
    String16 = 1 << 5
}

[StructLayout(LayoutKind.Sequential, Pack = 16)]
public struct FVariant
{
    public FVariantType Type;
    public FVariantUnion Union;
}

[StructLayout(LayoutKind.Explicit)]
public unsafe partial struct FVariantUnion
{
    [FieldOffset(0)]
    public long IntValue;

    [FieldOffset(0)]
    public double FloatValue;

    [FieldOffset(0)]
    public byte* String8;

    [FieldOffset(0)]
    public ushort* String16;

    [FieldOffset(0)]
    public nint Object;
}
