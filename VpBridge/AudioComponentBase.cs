namespace VpBridge;

public abstract class AudioComponentBase : AudioPluginBase, IComponent
{
    public abstract Guid ControllerClassId { get; }
    public IoMode IoMode { get; private set; }

    public virtual void SetState(IBStream state) { }
    public virtual void GetState(IBStream state) { }
    public abstract void OnActivate(bool isActive);

    public virtual bool TryGetRoutingInfo(in RoutingInfo inInfo, out RoutingInfo outInfo)
    {
        outInfo = default;
        return false;
    }

    public abstract IBusContainer BusContainer { get; }

    HResult IComponent.SetState(IBStream state)
    {
        SetState(state);
        return HResult.Ok;
    }

    HResult IComponent.GetState(IBStream state)
    {
        GetState(state);
        return HResult.Ok;
    }

    HResult IComponent.GetControllerClassId(out Guid classId)
    {
        classId = ControllerClassId;
        return HResult.Ok;
    }

    HResult IComponent.SetActive(bool state)
    {
        OnActivate(state);
        return HResult.Ok;
    }

    int IComponent.GetBusCount(MediaType type, BusDirection dir)
    {
        return BusContainer.GetBusList(type, dir).Length;
    }

    HResult IComponent.GetBusInfo(MediaType type, BusDirection dir, int index, out BusInfo bus)
    {
        var busInfo = BusContainer.GetBus(type, dir, index);
        bus = new()
        {
            MediaType = type,
            Direction = dir,
            ChannelCount = busInfo.ChannelCount,
            Flags = busInfo.Flags,
            BusType = busInfo.BusType,
            Name = busInfo.Name,
        };

        return HResult.Ok;
    }

    HResult IComponent.ActivateBus(MediaType type, BusDirection dir, int index, bool state)
    {
        BusContainer.GetBus(type, dir, index).IsActive = state;
        return HResult.Ok;
    }

    HResult IComponent.GetRoutingInfo(in RoutingInfo inInfo, out RoutingInfo outInfo)
    {
        return HResult.FromBool(TryGetRoutingInfo(in inInfo, out outInfo));
    }

    HResult IComponent.SetIoMode(IoMode mode)
    {
        IoMode = mode;
        return HResult.Ok;
    }
}
