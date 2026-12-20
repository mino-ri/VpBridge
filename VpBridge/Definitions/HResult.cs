using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VpBridge;

/// <summary>
/// Represents a result code returned by VST3 interface methods (<c>tresult</c>).
/// </summary>
/// <param name="value">The raw result code.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly struct HResult(uint value) : IEquatable<HResult>
{
    private readonly uint _value = value;

    /// <summary>
    /// The requested interface is not supported.
    /// </summary>
    public static readonly HResult NoInterface = new(OperatingSystem.IsWindows() ? 0x80004002u : 0x80000004u);
    /// <summary>
    /// The operation succeeded.
    /// </summary>
    public static readonly HResult Ok = new(0x00000000);
    /// <summary>
    /// The operation succeeded with a <see langword="true"/> result. Same value as <see cref="Ok"/>.
    /// </summary>
    public static readonly HResult True = new(0x00000000);
    /// <summary>
    /// The operation succeeded with a <see langword="false"/> result, or the request was not accepted.
    /// This is not a failure code.
    /// </summary>
    public static readonly HResult False = new(0x00000001);
    /// <summary>
    /// The object is not initialized.
    /// </summary>
    public static readonly HResult NotInitialized = new(0x8000FFFFu);
    /// <summary>
    /// An argument is invalid.
    /// </summary>
    public static readonly HResult InvalidArgument = new(OperatingSystem.IsWindows() ? 0x80070057u : 0x80000003u);
    /// <summary>
    /// The method is not implemented.
    /// </summary>
    public static readonly HResult NotImplemented = new(OperatingSystem.IsWindows() ? 0x80004001u : 0x80000001u);
    /// <summary>
    /// An unspecified internal error occurred.
    /// </summary>
    public static readonly HResult InternalError = new(OperatingSystem.IsWindows() ? 0x80004005u : 0x80000008u);
    /// <summary>
    /// Memory allocation failed.
    /// </summary>
    public static readonly HResult OutOfMemory = new(OperatingSystem.IsWindows() ? 0x8007000Eu : 0x80000002u);

    /// <summary>
    /// Converts a boolean result into <see cref="True"/> or <see cref="False"/>.
    /// </summary>
    /// <param name="result">The boolean result.</param>
    /// <returns><see cref="True"/> if <paramref name="result"/> is <see langword="true"/>; otherwise, <see cref="False"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HResult FromBool(bool result) => result ? True : False;

    /// <summary>
    /// Converts an exception into the corresponding result code.
    /// </summary>
    /// <param name="ex">The exception to convert.</param>
    /// <returns>
    /// <see cref="NoInterface"/> for <see cref="InvalidCastException"/>,
    /// <see cref="InvalidArgument"/> for <see cref="ArgumentException"/>,
    /// <see cref="NotImplemented"/> for <see cref="NotImplementedException"/>,
    /// <see cref="OutOfMemory"/> for <see cref="OutOfMemoryException"/>,
    /// <see cref="Exception.HResult"/> for <see cref="COMException"/>,
    /// and <see cref="InternalError"/> otherwise.
    /// </returns>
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

    /// <summary>
    /// Gets whether this represents success. (<see cref="True"/> and <see cref="False"/> are both successes.)
    /// </summary>
    public bool IsSuccess => _value < 0x80000000u;

    /// <summary>
    /// Gets whether this represents failure.
    /// </summary>
    public bool IsFailure => _value >= 0x80000000u;

    /// <summary>
    /// Throws an exception corresponding to this result code if it represents failure.
    /// </summary>
    /// <exception cref="ArgumentException">This is <see cref="InvalidArgument"/>.</exception>
    /// <exception cref="NotImplementedException">This is <see cref="NotImplemented"/>.</exception>
    /// <exception cref="OutOfMemoryException">This is <see cref="OutOfMemory"/>.</exception>
    /// <exception cref="InvalidCastException">This is <see cref="NoInterface"/>.</exception>
    /// <exception cref="COMException">This is any other failure code.</exception>
    public void ThrowIfFailed()
    {
        if (IsSuccess) return;

        if (this == InvalidArgument) throw new ArgumentException("An COM exception is thrown.");
        if (this == NotImplemented) throw new NotImplementedException("An COM exception is thrown.");
        if (this == OutOfMemory) throw new OutOfMemoryException("An COM exception is thrown.");
        if (this == NoInterface) throw new InvalidCastException("An COM exception is thrown.");
        throw new COMException("An COM exception is thrown.", (int)_value);
    }

    /// <summary>
    /// Throws an exception corresponding to this result code if it represents failure.
    /// </summary>
    /// <returns><see langword="true"/> if this represents success; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException">This is <see cref="InvalidArgument"/>.</exception>
    /// <exception cref="OutOfMemoryException">This is <see cref="OutOfMemory"/>.</exception>
    /// <exception cref="InvalidCastException">This is <see cref="NoInterface"/>.</exception>
    /// <exception cref="COMException">This is any other failure code.</exception>
    public bool ThrowIfFailedWithoutNotImplemented()
    {
        if (IsSuccess) return true;
        if (this == NotImplemented) return false;

        if (this == InvalidArgument) throw new ArgumentException("An COM exception is thrown.");
        if (this == OutOfMemory) throw new OutOfMemoryException("An COM exception is thrown.");
        if (this == NoInterface) throw new InvalidCastException("An COM exception is thrown.");
        throw new COMException("An COM exception is thrown.", (int)_value);
    }
    /// <summary>
    /// Throws an exception if this represents failure; otherwise, converts this into a boolean.
    /// </summary>
    /// <returns><see langword="true"/> if this is <see cref="True"/>; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="Exception">This represents failure. See <see cref="ThrowIfFailed"/> for the exception types.</exception>
    public bool ToBoolOrThrowIfFailed()
    {
        ThrowIfFailed();
        return this == True;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is HResult other && _value == other._value;

    /// <inheritdoc />
    public override int GetHashCode() => _value.GetHashCode();

    /// <inheritdoc />
    public bool Equals(HResult other) => _value == other._value;

    /// <summary>
    /// Determines whether two result codes are equal.
    /// </summary>
    public static bool operator ==(HResult left, HResult right) => left._value == right._value;

    /// <summary>
    /// Determines whether two result codes are not equal.
    /// </summary>
    public static bool operator !=(HResult left, HResult right) => left._value != right._value;

    /// <summary>
    /// Converts a result code into its raw 32-bit signed integer representation.
    /// </summary>
    public static implicit operator int(HResult result) => (int)result._value;

    /// <summary>
    /// Converts a raw 32-bit signed integer into a result code.
    /// </summary>
    public static implicit operator HResult(int result) => new((uint)result);
}
