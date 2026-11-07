using System.Diagnostics.CodeAnalysis;

namespace VpBridge;

/// <summary>
/// Holds a reference to a native COM object. (only if necessary)
/// Make sure to call <see cref="IDisposable.Dispose"/>.
/// </summary>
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
    /// Releases the reference to a native COM object. (only if necessary)
    /// </summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, true)) return;

        (Value as NativeIUnknown)?.Release();
    }
}

public static class ComRef
{
    /// <summary>
    /// あらかじめ参照カウントを取得した COM オブジェクトをラップします。
    /// </summary>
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
    [return: NotNullIfNotNull(nameof(value))]
    public static ComRef<T>? Retain<T>(this T? value)
        where T : class, IUnknown
    {
        (value as NativeIUnknown)?.AddRef();
        return value is null ? null : new(value);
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
