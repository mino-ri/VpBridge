using System.Runtime.CompilerServices;

namespace VpBridge.Interop;

/// <summary>
/// ネイティブから受け取った COM オブジェクトを、QueryInterface によって <typeparamref name="T"/> として変換します。
/// ABI 上の型が <typeparamref name="T"/> と異なるパラメーター (IPluginBase.initialize の FUnknown* など) や、
/// 別のインターフェイスのポインターが渡されうる <see cref="IUnknown"/> 型のパラメーターに使います。
/// </summary>
internal static class QueryInterfaceMarshaller<T>
    where T : class, IUnknown
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ScopedComPtr ToNativeIn(T? managed) => ComObjectMarshaller.ToNativeIn(managed);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ScopedRef<T> ToManagedIn(nint native) => ComObjectMarshaller.ToManagedInByQueryInterface<T>(native);
}
