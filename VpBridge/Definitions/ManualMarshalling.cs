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

unsafe partial class NativeIMidiMapping2
{

    public partial HResult GetMidi2ControllerAssignments(BusDirection direction, Span<Midi2ControllerParamIdAssignment> list)
    {
        CheckObjectDisposed();

        fixed (Midi2ControllerParamIdAssignment* n_list = list)
        {
            var nativeArray = new NativeArray<Midi2ControllerParamIdAssignment>(n_list, (uint)list.Length);
            return _comPtr.GetVtbl<IMidiMapping2Vtbl>()->GetMidi2ControllerAssignments(_comPtr, direction, &nativeArray);
        }
    }

    public partial HResult GetMidi1ControllerAssignments(BusDirection direction, Span<Midi1ControllerParamIdAssignment> list)
    {
        CheckObjectDisposed();

        fixed (Midi1ControllerParamIdAssignment* n_list = list)
        {
            var nativeArray = new NativeArray<Midi1ControllerParamIdAssignment>(n_list, (uint)list.Length);
            return _comPtr.GetVtbl<IMidiMapping2Vtbl>()->GetMidi1ControllerAssignments(_comPtr, direction, &nativeArray);
        }
    }
}

unsafe partial struct IMidiMapping2Vtbl
{
    private static partial int Abi_GetMidi2ControllerAssignments(ComPtr self, BusDirection direction, NativeArray<Midi2ControllerParamIdAssignment>* list)
    {
        try
        {
            if (list == null) return HResult.InvalidArgument;
            return self.GetManaged<IMidiMapping2>().GetMidi2ControllerAssignments(direction, list->AsSpan());
        }
        catch (Exception ex)
        {
            return HResult.FromException(ex);
        }
    }

    private static partial int Abi_GetMidi1ControllerAssignments(ComPtr self, BusDirection direction, NativeArray<Midi1ControllerParamIdAssignment>* list)
    {
        try
        {
            if (list == null) return HResult.InvalidArgument;
            return self.GetManaged<IMidiMapping2>().GetMidi1ControllerAssignments(direction, list->AsSpan());
        }
        catch (Exception ex)
        {
            return HResult.FromException(ex);
        }
    }
}

unsafe partial class NativeINoteExpressionPhysicalUIMapping
{
    public partial HResult GetPhysicalUIMapping(int busIndex, short channel, Span<PhysicalUIMap> list)
    {
        CheckObjectDisposed();

        fixed (PhysicalUIMap* n_list = list)
        {
            var nativeArray = new NativeArray<PhysicalUIMap>(n_list, (uint)list.Length);
            return _comPtr.GetVtbl<INoteExpressionPhysicalUIMappingVtbl>()->GetPhysicalUIMapping(_comPtr, busIndex, channel, &nativeArray);
        }
    }
}

unsafe partial struct INoteExpressionPhysicalUIMappingVtbl
{
    private static partial int Abi_GetPhysicalUIMapping(ComPtr self, int busIndex, short channel, NativeArray<PhysicalUIMap>* list)
    {
        try
        {
            if (list == null) return HResult.InvalidArgument;
            return self.GetManaged<INoteExpressionPhysicalUIMapping>().GetPhysicalUIMapping(busIndex, channel, list->AsSpan());
        }
        catch (Exception ex)
        {
            return HResult.FromException(ex);
        }
    }
}
