using System.Runtime.InteropServices;

namespace VpBridge;

/// <summary>
/// Specifies the type of the value stored in <see cref="FVariant"/>.
/// </summary>
public enum FVariantType : ushort
{
    /// <summary>
    /// No value is stored.
    /// </summary>
    Empty = 0,
    /// <summary>
    /// <see cref="FVariantUnion.IntValue"/> is valid.
    /// </summary>
    Integer = 1 << 0,
    /// <summary>
    /// <see cref="FVariantUnion.FloatValue"/> is valid.
    /// </summary>
    Float = 1 << 1,
    /// <summary>
    /// <see cref="FVariantUnion.String8"/> is valid.
    /// </summary>
    String8 = 1 << 2,
    /// <summary>
    /// <see cref="FVariantUnion.Object"/> is valid.
    /// </summary>
    Object = 1 << 3,
    /// <summary>
    /// The variant owns the stored object or string.
    /// </summary>
    Owner = 1 << 4,
    /// <summary>
    /// <see cref="FVariantUnion.String16"/> is valid.
    /// </summary>
    String16 = 1 << 5
}

/// <summary>
/// Represents a variant value that can hold an integer, a floating-point number, a string or an object.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public struct FVariant
{
    /// <summary>
    /// The type of the stored value.
    /// </summary>
    public FVariantType Type;

    /// <summary>
    /// The stored value. Which field is valid is determined by <see cref="Type"/>.
    /// </summary>
    public FVariantUnion Union;
}

/// <summary>
/// Represents the value storage of <see cref="FVariant"/>. All fields share the same memory.
/// </summary>
[StructLayout(LayoutKind.Explicit)]
public unsafe partial struct FVariantUnion
{
    /// <summary>
    /// Integer value.
    /// </summary>
    [FieldOffset(0)]
    public long IntValue;

    /// <summary>
    /// Floating-point value.
    /// </summary>
    [FieldOffset(0)]
    public double FloatValue;

    /// <summary>
    /// Pointer to a null-terminated 8-bit string.
    /// </summary>
    [FieldOffset(0)]
    public byte* String8;

    /// <summary>
    /// Pointer to a null-terminated 16-bit string.
    /// </summary>
    [FieldOffset(0)]
    public ushort* String16;

    /// <summary>
    /// Pointer to a native COM object.
    /// </summary>
    [FieldOffset(0)]
    public nint Object;
}
