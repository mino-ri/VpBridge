namespace VpBridge.Interop;

// 実際には使われていないが、型の対応付けのために必要なので消さないこと
internal static class NativeArrayMarshaller<T>
    where T : unmanaged
{
    public unsafe static Span<T> ToManaged(NativeArray<T> *native) => native->AsSpan();
}
