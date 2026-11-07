using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace VpBridge;

[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe struct Fuid(Guid guid)
{
    private Vtbl* _vtbl = PVTable;

    public Guid Guid = guid;

    public void SetVtblIfNull()
    {
        if (_vtbl == null)
        {
            _vtbl = PVTable;
        }
    }

    [FixedAddressValueType]
    private static readonly Vtbl VTable = new(&NativeDestructor);
    private static readonly Vtbl* PVTable = (Vtbl*)Unsafe.AsPointer(ref VTable);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvMemberFunction)])]
    private static void NativeDestructor(Fuid* _) { }

    private readonly struct Vtbl(delegate* unmanaged[MemberFunction]<Fuid*, void> destructor)
    {
        public readonly delegate* unmanaged[MemberFunction]<Fuid*, void> Destructor = destructor;
        public readonly delegate* unmanaged[MemberFunction]<Fuid*, void> Dummy = destructor;
    }
}

[StructLayout(LayoutKind.Sequential)]
[InlineArray(64)]
internal struct String64
{
    private char _field;

    public void CopyFrom(ReadOnlySpan<char> value) => value.CopyTo(this);
    public void CopyFrom(string value) => value.AsSpan().CopyTo(this);
    public readonly void CopyTo(Span<char> target) => ((ReadOnlySpan<char>)this).CopyTo(target);
    public override readonly string ToString() => (string)this;

    public static implicit operator String64(string str)
    {
        String64 result = default;
        result.CopyFrom(str);
        return result;
    }

    public static implicit operator string(in String64 str)
    {
        return new string(((ReadOnlySpan<char>)str).TrimEnd('\0'));
    }
}

/// <summary>
/// Represents a fixed-length string of 128 Unicode characters.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[InlineArray(128)]
public struct String128
{
    private char _field;

    public void CopyFrom(ReadOnlySpan<char> value) => value.CopyTo(this);
    public void CopyFrom(string value) => value.AsSpan().CopyTo(this);
    public readonly void CopyTo(Span<char> target) => ((ReadOnlySpan<char>)this).CopyTo(target);
    public override readonly string ToString() => (string)this;

    public static implicit operator String128(string str)
    {
        String128 result = default;
        result.CopyFrom(str);
        return result;
    }

    public static implicit operator string(in String128 str)
    {
        return new string(((ReadOnlySpan<char>)str).TrimEnd('\0'));
    }
}

[StructLayout(LayoutKind.Sequential)]
[InlineArray(16)]
internal struct Byte16
{
    private byte _field;

    public void CopyFrom(ReadOnlySpan<byte> value) => value.CopyTo(this);
    public void CopyFrom(string value) => Encoding.UTF8.GetBytes(value, this);
    public override readonly string ToString() => (string)this;

    public static implicit operator Byte16(string str)
    {
        Byte16 result = default;
        result.CopyFrom(str);
        return result;
    }

    public static implicit operator string(in Byte16 str)
    {
        return Encoding.UTF8.GetString(((ReadOnlySpan<byte>)str).TrimEnd<byte>(0));
    }
}

[StructLayout(LayoutKind.Sequential)]
[InlineArray(32)]
internal struct Byte32 : IEquatable<Byte32>
{
    private byte _field;

    public void CopyFrom(ReadOnlySpan<byte> value) => value.CopyTo(this);
    public void CopyFrom(string value) => Encoding.UTF8.GetBytes(value, this);
    public override readonly string ToString() => (string)this;
    public readonly bool Equals(Byte32 other) => ((ReadOnlySpan<byte>)this).SequenceEqual(other);
    public readonly override bool Equals(object? obj) => obj is Byte32 byte32 && Equals(byte32);
    public readonly override int GetHashCode()
    {
        var hashCode = 0;
        foreach (var item in this)
        {
            hashCode = (hashCode, item).GetHashCode();
        }

        return hashCode;
    }

    public static bool operator ==(Byte32 left, Byte32 right) => left.Equals(right);
    public static bool operator !=(Byte32 left, Byte32 right) => !left.Equals(right);

    public static implicit operator Byte32(string str)
    {
        Byte32 result = default;
        result.CopyFrom(str);
        return result;
    }

    public static implicit operator string(in Byte32 str)
    {
        return Encoding.UTF8.GetString(((ReadOnlySpan<byte>)str).TrimEnd<byte>(0));
    }
}

[StructLayout(LayoutKind.Sequential)]
[InlineArray(64)]
internal struct Byte64
{
    private byte _field;

    public void CopyFrom(ReadOnlySpan<byte> value) => value.CopyTo(this);
    public void CopyFrom(string value) => Encoding.UTF8.GetBytes(value, this);
    public override readonly string ToString() => (string)this;

    public static implicit operator Byte64(string str)
    {
        Byte64 result = default;
        result.CopyFrom(str);
        return result;
    }

    public static implicit operator string(in Byte64 str)
    {
        return Encoding.UTF8.GetString(((ReadOnlySpan<byte>)str).TrimEnd<byte>(0));
    }
}

[StructLayout(LayoutKind.Sequential)]
[InlineArray(128)]
internal struct Byte128 : IEquatable<Byte128>
{
    private byte _field;

    public void CopyFrom(ReadOnlySpan<byte> value) => value.CopyTo(this);
    public void CopyFrom(string value) => Encoding.UTF8.GetBytes(value, this);
    public readonly bool Equals(Byte128 other) => ((ReadOnlySpan<byte>)this).SequenceEqual(other);
    public readonly override bool Equals(object? obj) => obj is Byte128 byte32 && Equals(byte32);
    public readonly override int GetHashCode()
    {
        var hashCode = 0;
        foreach (var item in this)
        {
            hashCode = (hashCode, item).GetHashCode();
        }

        return hashCode;
    }

    public static bool operator ==(Byte128 left, Byte128 right) => left.Equals(right);
    public static bool operator !=(Byte128 left, Byte128 right) => !left.Equals(right);

    public static implicit operator Byte128(string str)
    {
        Byte128 result = default;
        result.CopyFrom(str);
        return result;
    }

    public static implicit operator string(in Byte128 str)
    {
        return Encoding.UTF8.GetString(((ReadOnlySpan<byte>)str).TrimEnd<byte>(0));
    }
}

[StructLayout(LayoutKind.Sequential)]
[InlineArray(256)]
internal struct Byte256
{
    private byte _field;

    public void CopyFrom(ReadOnlySpan<byte> value) => value.CopyTo(this);
    public void CopyFrom(string value) => Encoding.UTF8.GetBytes(value, this);

    public static implicit operator Byte256(string str)
    {
        Byte256 result = default;
        result.CopyFrom(str);
        return result;
    }

    public static implicit operator string(in Byte256 str)
    {
        return Encoding.UTF8.GetString(((ReadOnlySpan<byte>)str).TrimEnd<byte>(0));
    }
}
