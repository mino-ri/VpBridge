namespace VpBridge;

/// <summary>
/// Represents implementation of <see cref="IAudioBusInfo"/>.
/// </summary>
/// <param name="name">Bus name.</param>
/// <param name="speakerArrangement">Initial speaker arrangement.</param>
/// <param name="busType">Bus type.</param>
/// <param name="flags">Bus flags. If <see cref="BusFlags.DefaultActive"/> is set, the bus is initially active.</param>
public class AudioBus(
    string name,
    SpeakerArrangement speakerArrangement = SpeakerArrangement.SpeakerStereo,
    BusType busType = BusType.Main,
    BusFlags flags = BusFlags.DefaultActive)
    : IAudioBusInfo
{
    /// <inheritdoc />
    public string Name { get; } = name;

    /// <inheritdoc />
    public int ChannelCount => SpeakerArrangement.GetChannelCount();

    /// <inheritdoc />
    public BusType BusType { get; } = busType;

    /// <inheritdoc />
    public BusFlags Flags { get; } = flags;

    /// <inheritdoc />
    public bool IsActive { get; set; } = flags.HasFlag(BusFlags.DefaultActive);

    /// <inheritdoc />
    public SpeakerArrangement SpeakerArrangement { get; set; } = speakerArrangement;

    /// <summary>
    /// Latency in samples notified by the host.
    /// </summary>
    public uint SpeakerLatencySamples { get; set; }
}

/// <summary>
/// Represents implementation of <see cref="IEventBusInfo"/>.
/// </summary>
/// <param name="name">Bus name.</param>
/// <param name="channelCount">Number of event channels.</param>
/// <param name="busType">Bus type.</param>
/// <param name="flags">Bus flags. If <see cref="BusFlags.DefaultActive"/> is set, the bus is initially active.</param>
public class EventBus(string name, int channelCount, BusType busType = BusType.Main, BusFlags flags = BusFlags.DefaultActive)
    : IEventBusInfo
{
    /// <inheritdoc />
    public string Name { get; } = name;

    /// <inheritdoc />
    public int ChannelCount { get; } = channelCount;

    /// <inheritdoc />
    public BusType BusType { get; } = busType;

    /// <inheritdoc />
    public BusFlags Flags { get; } = flags;

    /// <inheritdoc />
    public bool IsActive { get; set; } = flags.HasFlag(BusFlags.DefaultActive);
}

/// <summary>
/// Represents implementation of <see cref="IBusContainer"/> that holds fixed bus arrays.
/// </summary>
/// <param name="audioInputBuses">Audio input buses.</param>
/// <param name="audioOutputBuses">Audio output buses.</param>
/// <param name="eventInputBuses">Event input buses.</param>
/// <param name="eventOutputBuses">Event output buses.</param>
public class BusContainer(AudioBus[]? audioInputBuses = null, AudioBus[]? audioOutputBuses = null, EventBus[]? eventInputBuses = null, EventBus[]? eventOutputBuses = null) : IBusContainer
{
    /// <inheritdoc />
    public ReadOnlySpan<IAudioBusInfo> GetAllAudioInputBuses() => audioInputBuses ??= [];

    /// <inheritdoc />
    public ReadOnlySpan<IAudioBusInfo> GetAllAudioOutputBuses() => audioOutputBuses ??= [];

    /// <inheritdoc />
    public ReadOnlySpan<IEventBusInfo> GetAllEventInputBuses() => eventInputBuses ??= [];

    /// <inheritdoc />
    public ReadOnlySpan<IEventBusInfo> GetAllEventOutputBuses() => eventOutputBuses ??= [];
}
