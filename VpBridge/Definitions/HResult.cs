using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VpBridge;

[StructLayout(LayoutKind.Sequential)]
public readonly struct HResult(uint value) : IEquatable<HResult>
{
    private readonly uint _value = value;

    public static readonly HResult NoInterface = new(OperatingSystem.IsWindows() ? 0x80004002u : 0x80000004u);
    public static readonly HResult Ok = new(0x00000000);
    public static readonly HResult True = new(0x00000000);
    public static readonly HResult False = new(0x00000001);
    public static readonly HResult NotInitialized = new(0x8000FFFFu);
    public static readonly HResult InvalidArgument = new(OperatingSystem.IsWindows() ? 0x80070057u : 0x80000003u);
    public static readonly HResult NotImplemented = new(OperatingSystem.IsWindows() ? 0x80004001u : 0x80000001u);
    public static readonly HResult InternalError = new(OperatingSystem.IsWindows() ? 0x80004005u : 0x80000008u);
    public static readonly HResult OutOfMemory = new(OperatingSystem.IsWindows() ? 0x8007000Eu : 0x80000002u);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HResult FromBool(bool result) => result ? True : False;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HResult FromException(Exception ex) => ex switch
    {
        InvalidCastException => NoInterface,
        ArgumentException => InvalidArgument,
        NotImplementedException => NotImplemented,
        OutOfMemoryException => OutOfMemory,
        COMException com => com.HResult,
        _ => InternalError,
    };

    public bool IsSuccess => _value < 0x80000000u;

    public bool IsFailure => _value >= 0x80000000u;

    public void ThrowIfFailed()
    {
        if (IsSuccess) return;

        if (this == InvalidArgument) throw new ArgumentException("An COM exception is thrown.");
        if (this == NotImplemented) throw new NotImplementedException("An COM exception is thrown.");
        if (this == OutOfMemory) throw new OutOfMemoryException("An COM exception is thrown.");
        if (this == NoInterface) throw new InvalidCastException("An COM exception is thrown.");
        throw new COMException("An COM exception is thrown.", (int)_value);
    }

    public bool ToBoolOrThrowIfFaild()
    {
        ThrowIfFailed();
        return this == True;
    }

    public override bool Equals(object? obj) => obj is HResult other && _value == other._value;

    public override int GetHashCode() => _value.GetHashCode();

    public bool Equals(HResult other) => _value == other._value;

    public static bool operator ==(HResult left, HResult right) => left._value == right._value;

    public static bool operator !=(HResult left, HResult right) => left._value != right._value;

    public static implicit operator int(HResult result) => (int)result._value;

    public static implicit operator HResult(int result) => new((uint)result);
}
