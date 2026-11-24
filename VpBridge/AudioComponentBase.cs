using VpBridge.Interop;

namespace VpBridge;

/// <summary>
/// Provides a base implementation of <see cref="IComponent"/>.
/// </summary>
public abstract class AudioComponentBase : AudioPluginBase, IComponent
{
    private Guid? _controllerClassId;

    /// <summary>
    /// Gets the class identifier of the edit controller associated with this component.
    /// </summary>
    public abstract Guid ControllerClassId { get; }

    /// <summary>
    /// Gets the I/O mode set by the host.
    /// </summary>
    public IoMode IoMode { get; private set; }

    /// <summary>
    /// Called when the host restores the state of this component.
    /// </summary>
    /// <param name="state">The stream to read the state from.</param>
    public virtual void SetState(IBStream state) { }

    /// <summary>
    /// Called when the host saves the state of this component.
    /// </summary>
    /// <param name="state">The stream to write the state to.</param>
    public virtual void GetState(IBStream state) { }

    /// <summary>
    /// Called when this component is activated or deactivated.
    /// </summary>
    /// <param name="isActive"><see langword="true"/> if the component is activated; <see langword="false"/> if deactivated.</param>
    public abstract void OnActivate(bool isActive);

    /// <summary>
    /// Gets the routing information from an input to an output.
    /// </summary>
    /// <param name="inInfo">The input routing information.</param>
    /// <param name="outInfo">When this method returns <see langword="true"/>, contains the output routing information.</param>
    /// <returns><see langword="true"/> if routing information is available; otherwise, <see langword="false"/>. The default implementation returns <see langword="false"/>.</returns>
    public virtual bool TryGetRoutingInfo(in RoutingInfo inInfo, out RoutingInfo outInfo)
    {
        outInfo = default;
        return false;
    }

    /// <summary>
    /// Gets the buses of this component.
    /// </summary>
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
        classId = (_controllerClassId ??= ControllerClassId.CrossPlatform());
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
