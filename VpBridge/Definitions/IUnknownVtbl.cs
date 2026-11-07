using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using VpBridge.Interop;

namespace VpBridge;

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct IUnknownVtbl : IVtbl<IUnknownVtbl>
{
    public delegate* unmanaged[MemberFunction]<ComPtr, Guid*, nint*, int> QueryInterface;
    public delegate* unmanaged[MemberFunction]<ComPtr, uint> AddRef;
    public delegate* unmanaged[MemberFunction]<ComPtr, uint> Release;

    [FixedAddressValueType]
    private static readonly Guid ComIid = new("00000000-0000-0000-C000-000000000046");
    [FixedAddressValueType]
    private static readonly IUnknownVtbl Vtable = new()
    {
        QueryInterface = &AbiQueryInterface,
        AddRef = &AbiAddRef,
        Release = &AbiRelease,
    };

    public static Guid* Iid => (Guid*)Unsafe.AsPointer(in ComIid);
    public static IUnknownVtbl* ManagedVtbl => (IUnknownVtbl*)Unsafe.AsPointer(in Vtable);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvMemberFunction)])]
    private static int AbiQueryInterface(ComPtr self, Guid* guid, nint* result)
    {
        if (guid == null || result == null) return HResult.InvalidArgument;

        try
        {
            return self.GetManagedWrapper().QueryInterface(guid, out Unsafe.AsRef<ComPtr>(result));
        }
        catch (Exception ex)
        {
            return HResult.FromException(ex);
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvMemberFunction)])]
    private static uint AbiAddRef(ComPtr self)
    {
        try
        {
            return self.GetManagedWrapper().AddRef();
        }
        catch
        {
            return 0;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvMemberFunction)])]
    private static uint AbiRelease(ComPtr self)
    {
        try
        {
            return self.GetManagedWrapper().Release();
        }
        catch
        {
            return 0;
        }
    }
}
