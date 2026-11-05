using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VpBridge.Interop;

[StructLayout(LayoutKind.Sequential)]
internal unsafe readonly struct ComPtr(nint nativePtr) : IEquatable<ComPtr>
{
    public ComPtr(void* ptr) : this((nint)ptr) { }

    public static readonly ComPtr Null = new(nint.Zero);

    public readonly nint Native = nativePtr;
    
    public bool IsNull => Native == nint.Zero;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T* GetVtbl<T>() where T : unmanaged => *(T**)Native;

    /// <summary>
    /// このポインターが <see cref="ManagedComHandle"/> を指していることが分かっている場合に、それが保持するオブジェクトを取得します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T GetManaged<T>() where T : class, IUnknown
    {
        // 正しく使う限りは null にならない
        ((ManagedComHandle*)Native)->ParentHandle.TryGetTarget(out var target);
        return (T)target!.Target;
    }

    /// <summary>
    /// このポインターが <see cref="ManagedComHandle"/> を指していることが分かっている場合に、それが保持する<see cref="ManagedComWrapper"/>を取得します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ManagedComWrapper GetManagedWrapper()
    {
        // 正しく使う限りは null にならない
        ((ManagedComHandle*)Native)->ParentHandle.TryGetTarget(out var target);
        return target!;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public uint AddRef() => (*(IUnknownVtbl**)Native)->AddRef(this);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public uint Release() => (*(IUnknownVtbl**)Native)->Release(this);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public uint ReleaseIfNotNull() => IsNull ? 0 : (*(IUnknownVtbl**)Native)->Release(this);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public HResult QueryInterface(Guid* guid, out ComPtr result)
    {
        ComPtr interfacePointer = default;
        var hResult = (*(IUnknownVtbl**)Native)->QueryInterface(this, guid, (nint*)&interfacePointer);
        result = interfacePointer;
        return hResult;
    }

    public override string ToString() => Native.ToString();
    public override int GetHashCode() => Native.GetHashCode();
    public override bool Equals(object? obj) => obj is ComPtr ptr && Equals(ptr);

    public bool Equals(ComPtr other) => Native == other.Native;

    public static bool operator ==(ComPtr a, ComPtr b) => a.Native == b.Native;
    public static bool operator !=(ComPtr a, ComPtr b) => a.Native != b.Native;
}

/// <summary>
/// 自動生成コード用: ネイティブ関数への入力に使用する、 using を使ってマネージドコードからの参照期限が明確化できる <see cref="ComPtr"/> を表します。
/// </summary>
internal readonly ref struct ScopedComPtr(ComPtr comPtr)
{
    private readonly ComPtr _comPtr = comPtr;
    public readonly nint Value => _comPtr.Native;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => _comPtr.ReleaseIfNotNull();
}
