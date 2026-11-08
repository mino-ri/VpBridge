namespace VpBridge;

/// <summary>
/// Represents a bus of an audio component.
/// </summary>
public interface IBusInfo
{
    /// <summary>
    /// Bus name.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Number of channels.
    /// </summary>
    int ChannelCount { get; }

    /// <summary>
    /// Bus type (main or auxiliary).
    /// </summary>
    BusType BusType { get; }

    /// <summary>
    /// Bus flags.
    /// </summary>
    BusFlags Flags { get; }

    /// <summary>
    /// Whether the bus is activated. Set by the host.
    /// </summary>
    bool IsActive { get; set; }
}

/// <summary>
/// Represents an event bus.
/// </summary>
public interface IEventBusInfo : IBusInfo;

/// <summary>
/// Represents an audio bus.
/// </summary>
public interface IAudioBusInfo : IBusInfo
{
    /// <summary>
    /// Speaker arrangement of the bus.
    /// </summary>
    SpeakerArrangement SpeakerArrangement { get; set; }

    /// <summary>
    /// Latency in samples notified by the host.
    /// </summary>
    int SpeakerLatencySamples { set; }
}

/// <summary>
/// Represents the set of buses of an audio component.
/// </summary>
public interface IBusContainer
{
    /// <summary>
    /// Gets all audio input buses.
    /// </summary>
    /// <returns>The audio input buses.</returns>
    ReadOnlySpan<IAudioBusInfo> GetAllAudioInputBuses();
    /// <summary>
    /// Gets all audio output buses.
    /// </summary>
    /// <returns>The audio output buses.</returns>
    ReadOnlySpan<IAudioBusInfo> GetAllAudioOutputBuses();
    /// <summary>
    /// Gets all event input buses.
    /// </summary>
    /// <returns>The event input buses.</returns>
    ReadOnlySpan<IEventBusInfo> GetAllEventInputBuses();
    /// <summary>
    /// Gets all event output buses.
    /// </summary>
    /// <returns>The event output buses.</returns>
    ReadOnlySpan<IEventBusInfo> GetAllEventOutputBuses();
}

/// <summary>
/// Provides extension methods for <see cref="IBusContainer"/>.
/// </summary>
public static class BusContainerExtensions
{
    /// <summary>
    /// Gets the buses of the specified media type and direction.
    /// </summary>
    ///
    /// <param name="container">The bus container.</param>
    /// <param name="type">The media type of the buses.</param>
    /// <param name="dir">The direction of the buses.</param>
    /// <returns>The buses.</returns>
    /// <exception cref="ArgumentException"><paramref name="type"/> or <paramref name="dir"/> is invalid.</exception>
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

    /// <summary>
    /// Gets the bus of the specified media type, direction and index.
    /// </summary>
    ///
    /// <param name="container">The bus container.</param>
    /// <param name="type">The media type of the buses.</param>
    /// <param name="dir">The direction of the buses.</param>
    /// <param name="index">The index of the bus.</param>
    /// <returns>The bus.</returns>
    /// <exception cref="ArgumentException"><paramref name="type"/> or <paramref name="dir"/> is invalid, or <paramref name="index"/> is out of range.</exception>
    public static IBusInfo GetBus(this IBusContainer container, MediaType type, BusDirection dir, int index)
    {
        var busList = container.GetBusList(type, dir);
        if (busList.Length <= (uint)index) throw new ArgumentException("The index is out of range.", nameof(index));
        return busList[index];
    }

    /// <summary>
    /// Gets the audio buses of the specified direction.
    /// </summary>
    /// <param name="container">The bus container.</param>
    /// <param name="direction">The direction of the buses.</param>
    /// <returns>The audio buses.</returns>
    /// <exception cref="ArgumentException"><paramref name="direction"/> is invalid.</exception>
    public static ReadOnlySpan<IAudioBusInfo> GetAudioBusList(this IBusContainer container, BusDirection direction)
    {
        return direction switch
        {
            BusDirection.Input => container.GetAllAudioInputBuses(),
            BusDirection.Output => container.GetAllAudioOutputBuses(),
            _ => throw new ArgumentException("Invalid BusDirection."),
        };
    }

    /// <summary>
    /// Gets the audio bus of the specified direction and index.
    /// </summary>
    /// <param name="container">The bus container.</param>
    /// <param name="dir">The direction of the bus.</param>
    /// <param name="index">The index of the bus.</param>
    /// <returns>The audio bus.</returns>
    /// <exception cref="ArgumentException"><paramref name="dir"/> is invalid, or <paramref name="index"/> is out of range.</exception>
    public static IAudioBusInfo GetAudioBus(this IBusContainer container, BusDirection dir, int index)
    {
        var busList = container.GetAudioBusList(dir);
        if (busList.Length <= (uint)index) throw new ArgumentException("The index is out of range.", nameof(index));
        return busList[index];
    }

    /// <summary>
    /// Gets the event buses of the specified direction.
    /// </summary>
    /// <param name="container">The bus container.</param>
    /// <param name="direction">The direction of the buses.</param>
    /// <returns>The event buses.</returns>
    /// <exception cref="ArgumentException"><paramref name="direction"/> is invalid.</exception>
    public static ReadOnlySpan<IEventBusInfo> GetEventBusList(this IBusContainer container, BusDirection direction)
    {
        return direction switch
        {
            BusDirection.Input => container.GetAllEventInputBuses(),
            BusDirection.Output => container.GetAllEventOutputBuses(),
            _ => throw new ArgumentException("Invalid BusDirection."),
        };
    }

    /// <summary>
    /// Gets the event bus of the specified direction and index.
    /// </summary>
    /// <param name="container">The bus container.</param>
    /// <param name="dir">The direction of the bus.</param>
    /// <param name="index">The index of the bus.</param>
    /// <returns>The event bus.</returns>
    /// <exception cref="ArgumentException"><paramref name="dir"/> is invalid, or <paramref name="index"/> is out of range.</exception>
    public static IEventBusInfo GetEventBus(this IBusContainer container, BusDirection dir, int index)
    {
        var busList = container.GetEventBusList(dir);
        if (busList.Length <= (uint)index) throw new ArgumentException("The index is out of range.", nameof(index));
        return busList[index];
    }

    /// <summary>
    /// Determines whether the bus of the specified media type, direction and index is activated.
    /// </summary>
    ///
    /// <param name="container">The bus container.</param>
    /// <param name="type">The media type of the buses.</param>
    /// <param name="dir">The direction of the buses.</param>
    /// <param name="index">The index of the bus.</param>
    /// <returns><see langword="true"/> if the bus is activated; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="type"/> or <paramref name="dir"/> is invalid, or <paramref name="index"/> is out of range.</exception>
    public static bool IsBusActive(this IBusContainer container, MediaType type, BusDirection dir, int index)
    {
        return container.GetBus(type, dir, index).IsActive;
    }
}

/// <summary>
/// Represents implementation of <see cref="IAudioBusInfo"/>.
/// </summary>
/// <param name="name">Bus name.</param>
/// <param name="speakerArrangement">Initial speaker arrangement.</param>
/// <param name="busType">Bus type.</param>
/// <param name="flags">Bus flags. If <see cref="BusFlags.DefaultActive"/> is set, the bus is initially active.</param>
public class AudioBus(string name, SpeakerArrangement speakerArrangement, BusType busType = BusType.Main, BusFlags flags = BusFlags.DefaultActive)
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
    public int SpeakerLatencySamples { get; set; }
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
public class BusContainer(
    AudioBus[] audioInputBuses,
    AudioBus[] audioOutputBuses,
    EventBus[] eventInputBuses,
    EventBus[] eventOutputBuses)
    : IBusContainer
{
    /// <inheritdoc />
    public ReadOnlySpan<IAudioBusInfo> GetAllAudioInputBuses() => audioInputBuses;

    /// <inheritdoc />
    public ReadOnlySpan<IAudioBusInfo> GetAllAudioOutputBuses() => audioOutputBuses;

    /// <inheritdoc />
    public ReadOnlySpan<IEventBusInfo> GetAllEventInputBuses() => eventInputBuses;

    /// <inheritdoc />
    public ReadOnlySpan<IEventBusInfo> GetAllEventOutputBuses() => eventOutputBuses;
}
