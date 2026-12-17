using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace VpBridge.Interop;

internal static partial class ComObjectMarshaller
{
    private static readonly Dictionary<Guid, IComImplementation> Implementations = [];
    private static readonly ConditionalWeakTable<IUnknown, ManagedComWrapper> ManagedObjects = [];

    public static unsafe Guid* GetIid<T>() where T : class, IUnknown
    {
        return (Typed<T>.Implementation ?? throw new NotSupportedException($"{typeof(T).Name}はサポートされていません。")).Iid;
    }

    private static unsafe void Register<TInterface, TNative, TVtbl>()
        where TInterface : class, IUnknown
        where TNative : class, TInterface, INativeComWrapper<TNative>
        where TVtbl : unmanaged, IVtbl<TVtbl>
    {
        var implementation = new ComImplementation<TInterface, TNative, TVtbl>();
        Implementations.Add(*implementation.Iid, implementation);
        Typed<TInterface>.Implementation = implementation;
    }

    // マネージドオブジェクトをネイティブ COM オブジェクトに変換します。
    // ネイティブポインターは、この変換のために参照カウントが1確保されます。
    private static unsafe ComPtr QueryNativeInterface(IUnknown? managed, Guid* iid, bool weak)
    {
        if (managed is null)
        {
            return default;
        }

        // 元々ネイティブオブジェクトだった場合、ネイティブ側の参照カウントを確保
        if (managed is NativeIUnknown nativeIUnknown)
        {
            nativeIUnknown.QueryInterface(iid, out var comPtrFromNative).ThrowIfFailed();
            // 弱い参照として保持する場合は、このために参照カウントを保持しない
            if (weak) nativeIUnknown.Release();
            return comPtrFromNative;
        }

        ManagedComWrapper wrapper;
        do
        {
            wrapper = ManagedObjects.GetOrAdd(managed, static obj => new ManagedComWrapper(obj));
        }
        while (!wrapper.TryAddRef());

        wrapper.QueryInterface(iid, out var comPtr).ThrowIfFailed();
        // 戻り値として返すインターフェイスで1参照あるため、初期取得用の参照を解放する
        wrapper.Release();
        // 弱い参照として保持する場合は、この時点で参照カウントを0にする (マネージド側の参照がなくなったら消える)
        if (weak) wrapper.RetainManaged();
        return comPtr;
    }

    // マネージドオブジェクトをネイティブ COM オブジェクトに変換します。
    // ネイティブポインターは、この変換のために参照カウントを新たに1確保されますが、ScopedComPtr を using ステートメントで使うことで有効期限を制御します。
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe ScopedComPtr ToNativeIn<T>(T? managed)
        where T : class, IUnknown
    {
        return new(QueryNativeInterface(managed, GetIid<T>(), false));
    }

    // マネージドオブジェクトをネイティブ COM オブジェクトに変換します。
    // managed が保持している参照があれば、戻り値に移譲されます。
    public static unsafe nint ToNativeOut<T>(ComRef<T>? managed)
        where T : class, IUnknown
    {
        if (managed is null) return default;

        try
        {
            return QueryNativeInterface(managed.Value, GetIid<T>(), false).Native;
        }
        finally
        {
            // ToNative の呼び出しが参照カウントを1保持するため、元のオブジェクトの参照は解放する
            managed.Dispose();
        }
    }

    // マネージドオブジェクトをネイティブ COM オブジェクトに変換します。
    // managed が保持している参照があれば、戻り値に移譲されます。
    public static unsafe nint ToNativeOut<T>(ComRef<T>? managed, Guid* iid)
        where T : class, IUnknown
    {
        if (managed is null) return default;

        try
        {
            return QueryNativeInterface(managed.Value, iid, false).Native;
        }
        finally
        {
            // ToNative の呼び出しが参照カウントを1保持するため、元のオブジェクトの参照は解放する
            managed.Dispose();
        }
    }

    // マネージドオブジェクトを借用としてネイティブ COM オブジェクトに変換します。
    // ネイティブ側からの AddRef がない限りは参照カウントが0となり、オブジェクトは GC によって回収されます。
    internal static unsafe ComPtr ToNativeOutBorrowing<T>(T? managed)
        where T : class, IUnknown
    {
        return managed is null ? default : QueryNativeInterface(managed, GetIid<T>(), true);
    }

    // ToNativeOut{T}(ComRef{T} で確保された参照を解放します。
    // 自動生成コードで、出力の変換後に例外が発生した場合に使用されます。
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ReleaseNative(nint native)
    {
        Unsafe.As<nint, ComPtr>(ref native).ReleaseIfNotNull();
    }

    // ネイティブ COM オブジェクト QueryInterface を実行し、必要であればマネージドオブジェクトをアンラップします。
    public unsafe static T? QueryManagedInterface<T>(ComPtr native)
        where T : class, IUnknown
    {
        var impl = Typed<T>.Implementation ?? throw new NotSupportedException($"{typeof(T).Name} is not supported.");

        if (native.IsNull) return null;

        native.QueryInterface(impl.Iid, out var targetPtr).ThrowIfFailed();

        // ネイティブオブジェクト経由で返されたが、最終的な実態がマネージドである場合
        if (targetPtr.GetVtbl<IUnknownVtbl>() == impl.ManagedVtbl)
        {
            var managed = targetPtr.GetManaged<T>();
            // COM 参照としては残さないため Release する
            targetPtr.Release();
            return managed;
        }

        return impl.CreateManagedWrapper(targetPtr);
    }

    // ネイティブ COM オブジェクト QueryInterface を実行し、必要であればマネージドオブジェクトをアンラップします。
    public unsafe static bool TryQueryManagedInterface<T>(ComPtr native, [NotNullWhen(true)] out T? result)
        where T : class, IUnknown
    {
        var impl = Typed<T>.Implementation;
        if (impl is null || native.IsNull)
        {
            result = default!;
            return false;
        }

        if (native.QueryInterface(impl.Iid, out var targetPtr) != HResult.Ok)
        {
            result = default!;
            return false;
        }

        // ネイティブオブジェクト経由で返されたが、最終的な実態がマネージドである場合
        if (targetPtr.GetVtbl<IUnknownVtbl>() == impl.ManagedVtbl)
        {
            result = targetPtr.GetManaged<T>();
            // COM 参照としては残さないため Release する
            targetPtr.Release();
            return true;
        }

        result = impl.CreateManagedWrapper(targetPtr);
        return true;
    }

    // 既に T 型のインターフェイスポインターであることが分かっているネイティブ COM オブジェクトを、QueryInterface せずにマネージドオブジェクトに変換します。
    // native が保持している参照は、戻り値に移譲されます。
    // QueryInterface が別のオブジェクトを返す実装 (VST3 SDK の ReadOnlyBStream は元のストリームを返す) があるため、渡されたポインターをそのまま使います。
    private unsafe static T? WrapTypedInterface<T>(ComPtr native)
        where T : class, IUnknown
    {
        var impl = Typed<T>.Implementation ?? throw new NotSupportedException($"{typeof(T).Name} is not supported.");

        if (native.IsNull) return null;

        if (native.GetVtbl<IUnknownVtbl>() == impl.ManagedVtbl)
        {
            var managed = native.GetManaged<T>();
            // COM 参照としては残さないため Release する
            native.Release();
            return managed;
        }

        return impl.CreateManagedWrapper(native);
    }

    // T 型のネイティブ COM オブジェクトをマネージドオブジェクトに変換します。
    // native の参照カウントは変化せず、この変換のために参照カウントを1確保します。
    public static ScopedRef<T> ToManagedIn<T>(nint native)
        where T : class, IUnknown
    {
        var comPtr = Unsafe.As<nint, ComPtr>(ref native);
        if (!comPtr.IsNull) comPtr.AddRef();
        return new ScopedRef<T>(WrapTypedInterface<T>(comPtr));
    }

    // ネイティブ COM オブジェクトを、QueryInterface で T 型を取得してマネージドオブジェクトに変換します。
    // native の参照カウントは変化せず、この変換のために QueryInterface を実行して参照カウントを1確保します。
    // ABI 上の型が T と異なるパラメーター (IPluginBase.initialize の FUnknown* など) に使います。
    public static ScopedRef<T> ToManagedInByQueryInterface<T>(nint native)
        where T : class, IUnknown
    {
        var comPtr = Unsafe.As<nint, ComPtr>(ref native);
        return new ScopedRef<T>(QueryManagedInterface<T>(comPtr));
    }

    // T 型のネイティブ COM オブジェクトをマネージドオブジェクトに変換します。
    // native が保持している参照があれば、戻り値に移譲されます。
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ComRef<T>? ToManagedOut<T>(nint native)
        where T : class, IUnknown
    {
        return ComRef.Wrap(WrapTypedInterface<T>(Unsafe.As<nint, ComPtr>(ref native)));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ReleaseManagedComWrapperCache(ManagedComWrapper managed)
    {
        ManagedObjects.Remove(managed.Target);
    }

    public static unsafe IUnknownVtbl* QueryInterfaceManagedVtbl(IUnknown target, Guid* guid)
    {
        return Implementations.TryGetValue(*guid, out var impl) && impl.IsImplemented(target)
            ? impl.ManagedVtbl
            : (IUnknownVtbl*)null;
    }

    private class Typed<T> where T : class, IUnknown
    {
        public static IComImplementation<T>? Implementation;
    }

    private unsafe interface IComImplementation
    {
        Guid* Iid { get; }
        IUnknownVtbl* ManagedVtbl { get; }
        bool IsImplemented(IUnknown target);
    }

    private interface IComImplementation<T> : IComImplementation
        where T : class, IUnknown
    {
        T CreateManagedWrapper(ComPtr native);
    }

    private sealed class ComImplementation<TInterface, TNative, TVtbl> : IComImplementation<TInterface>
        where TInterface : class, IUnknown
        where TNative : class, TInterface, INativeComWrapper<TNative>
        where TVtbl : unmanaged, IVtbl<TVtbl>
    {
        public unsafe Guid* Iid => TVtbl.Iid;

        public unsafe IUnknownVtbl* ManagedVtbl => (IUnknownVtbl*)TVtbl.ManagedVtbl;

        public bool IsImplemented(IUnknown target) => target is TInterface;

        public TInterface CreateManagedWrapper(ComPtr native) => TNative.Create(native);
    }
}

internal unsafe interface IVtbl<T> where T : unmanaged, IVtbl<T>
{
    abstract static Guid* Iid { get; }
    abstract static T* ManagedVtbl { get; }
}

internal interface INativeComWrapper<T>
    where T : class, IUnknown, INativeComWrapper<T>
{
    abstract static T Create(ComPtr comPtr);
}
