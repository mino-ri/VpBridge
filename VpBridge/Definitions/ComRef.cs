using System.Diagnostics.CodeAnalysis;
using VpBridge.Interop;

namespace VpBridge;

/// <summary>
/// Holds a reference to a COM object.
/// If the object is a native COM object, a reference count is held; otherwise, the object is simply wrapped.
/// Make sure to call <see cref="Dispose"/>.
/// </summary>
/// <typeparam name="T">The COM interface type.</typeparam>
public sealed class ComRef<T> : IDisposable
    where T : class, IUnknown
{
    private bool _disposed;

    /// <summary>
    /// The COM object to which this object holds a reference.
    /// </summary>
    public T Value { get; }

    internal ComRef(T value)
    {
        Value = value;
    }

    /// <summary>
    /// Releases the reference to the COM object, if it is a native COM object.
    /// Subsequent calls have no effect.
    /// </summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, true)) return;

        (Value as NativeIUnknown)?.Release();
    }
}

/// <summary>
/// Provides helper methods for creating <see cref="ComRef{T}"/>.
/// </summary>
public static class ComRef
{
    // あらかじめ参照カウントを取得した COM オブジェクトをラップします。
    [return: NotNullIfNotNull(nameof(value))]
    internal static ComRef<T>? Wrap<T>(T? value)
        where T : class, IUnknown
    {
        return value is null ? null : new(value);
    }

    /// <summary>
    /// Retains a reference to <paramref name="value"/> if it is a native COM object.
    /// Otherwise, simply wraps <paramref name="value"/>.
    /// </summary>
    /// <typeparam name="T">The COM interface type.</typeparam>
    /// <param name="value">The COM object to retain.</param>
    /// <returns>A new <see cref="ComRef{T}"/> that holds the reference, or <see langword="null"/> if <paramref name="value"/> is <see langword="null"/>.</returns>
    [return: NotNullIfNotNull(nameof(value))]
    public static ComRef<T>? Retain<T>(this T? value)
        where T : class, IUnknown
    {
        (value as NativeIUnknown)?.AddRef();
        return value is null ? null : new(value);
    }

    /// <summary>
    /// Returns the pointer to the native COM object that references the managed object.
    /// </summary>
    /// <typeparam name="T">The COM interface type.</typeparam>
    /// <param name="value">The managed object to convert.</param>
    /// <returns>Pointer to the native COM object.</returns>
    public static nint ExportToNative<T>(this ComRef<T>? value)
        where T : class, IUnknown
    {
        return ComObjectMarshaller.ToNativeOut(value);
    }
}

/// <summary>
/// 自動生成コード用: マネージド関数への入力に使用する、 using を使ってデフォルトで確保した参照期限が明確化できる COM インターフェイスを表します。
/// </summary>
internal readonly ref struct ScopedRef<T>(T? value)
    where T : class, IUnknown
{
    public readonly T? Value = value;

    public readonly void Dispose()
    {
        (Value as NativeIUnknown)?.Release();
    }
}
