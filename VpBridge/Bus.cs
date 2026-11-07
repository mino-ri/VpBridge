namespace VpBridge;

public interface IBusInfo
{
    string Name { get; }

    int ChannelCount { get; }

    BusType BusType { get; }

    BusFlags Flags { get; }

    bool IsActive { get; set; }
}

public interface IEventBusInfo : IBusInfo;

public interface IAudioBusInfo : IBusInfo
{
    SpeakerArrangement SpeakerArrangement { get; set; }

    int SpeakerLatencySamples { set; }
}

public interface IBusContainer
{
    ReadOnlySpan<IAudioBusInfo> GetAllAudioInputBuses();
    ReadOnlySpan<IAudioBusInfo> GetAllAudioOutputBuses();
    ReadOnlySpan<IEventBusInfo> GetAllEventInputBuses();
    ReadOnlySpan<IEventBusInfo> GetAllEventOutputBuses();
}

public static class BusContainerExtensions
{
    public static ReadOnlySpan<IBusInfo> GetBusList(this IBusContainer container, MediaType type, BusDirection dir)
    {
        return (type, dir) switch
        {
            (MediaType.Audio, BusDirection.Input) => container.GetAllAudioInputBuses(),
            (MediaType.Audio, BusDirection.Output) => container.GetAllAudioOutputBuses(),
            (MediaType.Event, BusDirection.Input) => container.GetAllEventInputBuses(),
            (MediaType.Event, BusDirection.Output) => container.GetAllEventOutputBuses(),
            _ => throw new ArgumentException("Invalid MediaType or BusDirection."),
        };
    }

    public static IBusInfo GetBus(this IBusContainer container, MediaType type, BusDirection dir, int index)
    {
        var busList = container.GetBusList(type, dir);
        if (busList.Length <= (uint)index) throw new ArgumentException("The index is out of range.", nameof(index));
        return busList[index];
    }

    public static ReadOnlySpan<IAudioBusInfo> GetAudioBusList(this IBusContainer container, BusDirection direction)
    {
        return direction switch
        {
            BusDirection.Input => container.GetAllAudioInputBuses(),
            BusDirection.Output => container.GetAllAudioOutputBuses(),
            _ => throw new ArgumentException("Invalid BusDirection."),
        };
    }

    public static IAudioBusInfo GetAudioBus(this IBusContainer container, BusDirection dir, int index)
    {
        var busList = container.GetAudioBusList(dir);
        if (busList.Length <= (uint)index) throw new ArgumentException("The index is out of range.", nameof(index));
        return busList[index];
    }

    public static ReadOnlySpan<IEventBusInfo> GetEventBusList(this IBusContainer container, BusDirection direction)
    {
        return direction switch
        {
            BusDirection.Input => container.GetAllEventInputBuses(),
            BusDirection.Output => container.GetAllEventOutputBuses(),
            _ => throw new ArgumentException("Invalid BusDirection."),
        };
    }

    public static IEventBusInfo GetEventBus(this IBusContainer container, BusDirection dir, int index)
    {
        var busList = container.GetEventBusList(dir);
        if (busList.Length <= (uint)index) throw new ArgumentException("The index is out of range.", nameof(index));
        return busList[index];
    }

    public static bool IsBusActive(this IBusContainer container, MediaType type, BusDirection dir, int index)
    {
        return container.GetBus(type, dir, index).IsActive;
    }
}
