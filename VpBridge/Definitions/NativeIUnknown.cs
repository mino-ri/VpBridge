using System.Diagnostics.CodeAnalysis;
using VpBridge.Interop;

namespace VpBridge;

/// <summary>
/// ネイティブな COM オブジェクトをマネージド向けに利用するラッパー。
/// ネイティブオブジェクトから1つの参照カウントを保持し、マネージドオブジェクトからの参照がなくなった際にそれを解放します。
/// </summary>
internal unsafe class NativeIUnknown : IUnknown, INativeComWrapper<NativeIUnknown>
{
    protected readonly ComPtr _comPtr;
    private readonly Lock _lock = new();
    private uint _managedRefCount = 1; // 少なくとも COM 連携基盤が1つの参照を管理するため、デフォルトを1とする

    /// <summary>
    /// ネイティブ COM オブジェクトを表す <see cref="ComPtr"/> をマネージドオブジェクトとしてラップします。
    /// </summary>
    /// <param name="native">あらかじめ参照カウントを1取得した状態で渡してください。</param>
    public NativeIUnknown(ComPtr native)
    {
        if (native.IsNull) throw new ArgumentNullException(nameof(native));
        _comPtr = native;
    }

    static NativeIUnknown INativeComWrapper<NativeIUnknown>.Create(ComPtr comPtr) => new(comPtr);

    public ComRef<T> QueryInterface<T>() where T : class, IUnknown
    {
        CheckObjectDisposed();
        return ComRef.Wrap(ComObjectMarshaller.QueryManagedInterface<T>(_comPtr))!;
    }

    public bool TryQueryInterface<T>([NotNullWhen(true)] out ComRef<T>? result) where T : class, IUnknown
    {
        CheckObjectDisposed();
        var ok = ComObjectMarshaller.TryQueryManagedInterface<T>(_comPtr, out var value);
        result = ComRef.Wrap(value);
        return ok;
    }

    public HResult QueryInterface(Guid* iid, out ComPtr result)
    {
        CheckObjectDisposed();
        return _comPtr.QueryInterface(iid, out result);
    }

    protected void CheckObjectDisposed()
    {
#pragma warning disable CA1513 // AOT 制約のため、リフレクションを使わない
        if (_managedRefCount == 0) throw new ObjectDisposedException(nameof(NativeIUnknown));
#pragma warning restore CA1513
    }

    public void AddRef()
    {
        lock (_lock)
        {
            CheckObjectDisposed();
            _managedRefCount++;
        }
    }

    public void Release()
    {
        var shouldReleaseNative = false;
        lock (_lock)
        {
            if (_managedRefCount == 0) return;

            _managedRefCount--;

            if (_managedRefCount == 0) shouldReleaseNative = true;
        }

        if (shouldReleaseNative) _comPtr.Release();
    }

    public bool IsSameRef(NativeIUnknown other)
    {
        return _comPtr == other._comPtr;
    }
}
