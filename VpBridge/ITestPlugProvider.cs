using VpBridge.Interop;

namespace VpBridge;

unsafe partial class NativeITestPlugProvider
{
    public partial HResult GetComponentUid(out Guid uid)
    {
        CheckObjectDisposed();

        Fuid nUid = default;
        HResult hResult = _comPtr.GetVtbl<ITestPlugProviderVtbl>()->GetComponentUid(_comPtr, &nUid);

        uid = hResult.IsSuccess ? FuidMarshaller.ToManaged(nUid) : default;

        return hResult;
    }
}

unsafe partial struct ITestPlugProviderVtbl
{
    private static partial int Abi_GetComponentUid(ComPtr self, Fuid* uid)
    {
        if (uid == null) return HResult.InvalidArgument;
        HResult hResult = default;
        try
        {
            hResult = self.GetManaged<ITestPlugProvider>().GetComponentUid(out var mUid);
            uid->Guid = hResult.IsSuccess ? mUid : default;
            uid->SetVtblIfNull();

            return hResult;
        }
        catch (Exception ex)
        {
            uid->Guid = default;
            uid->SetVtblIfNull();
            return HResult.FromException(ex);
        }
    }
}
