using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace VpBridge;

/// <summary>
/// Provides a base implementation of an edit controller
/// (<see cref="IEditController"/>, <see cref="IEditController2"/>, <see cref="IMidiMapping"/>, <see cref="IMidiMapping2"/> and <see cref="IUnitInfo"/>).
/// </summary>
public abstract class EditControllerBase : AudioPluginBase, IEditController, IEditController2, IMidiMapping, IMidiMapping2, IUnitInfo
{
    private ComRef<IComponentHandler>? _handler = null;
    private ComRef<IComponentHandler2>? _handler2 = null;
    private IAudioUnit? _selectedUnit;

    /// <summary>
    /// Gets the parameters exposed to the host, keyed by parameter identifier.
    /// </summary>
    protected abstract IContainer<uint, IAudioParameter> Parameters { get; }
    /// <summary>
    /// Gets the program lists exposed to the host, keyed by program list identifier.
    /// </summary>
    protected abstract IContainer<int, IAudioProgramList> ProgramLists { get; }
    /// <summary>
    /// Gets the units exposed to the host, keyed by unit identifier.
    /// </summary>
    protected abstract IContainer<int, IAudioUnit> Units { get; }

    /// <summary>
    /// Called when the host restores the controller-specific state.
    /// </summary>
    /// <param name="state">The stream to read the state from.</param>
    protected virtual void SetState(IBStream state) { }
    /// <summary>
    /// Called when the host saves the controller-specific state.
    /// </summary>
    /// <param name="state">The stream to write the state to.</param>
    protected virtual void GetState(IBStream state) { }
    /// <summary>
    /// Called when the host passes the state of the audio processor component, so that the controller can synchronize with it.
    /// </summary>
    /// <param name="state">The stream written by the audio processor component.</param>
    protected virtual void SetComponentState(IBStream state) { }
    /// <summary>
    /// Creates an editor view.
    /// </summary>
    /// <param name="name">The name of the view type.</param>
    /// <returns>A new view, or <see langword="null"/> if not supported. The default implementation returns <see langword="null"/>.</returns>
    protected virtual IPlugView? CreateView(string name) => null;

    /// <summary>
    /// Gets the assignments of MIDI 1.0 controllers to parameters.
    /// </summary>
    /// <param name="direction">The bus direction.</param>
    /// <returns>The assignments. The default implementation returns an empty span.</returns>
    protected virtual ReadOnlySpan<Midi1ControllerParamIdAssignment> GetControllerAssignments(BusDirection direction) => [];
    /// <summary>
    /// Gets the assignments of MIDI 2.0 controllers to parameters.
    /// </summary>
    /// <param name="direction">The bus direction.</param>
    /// <returns>The assignments. The default implementation returns an empty span.</returns>
    protected virtual ReadOnlySpan<Midi2ControllerParamIdAssignment> GetMidi2ControllerAssignments(BusDirection direction) => [];
    /// <summary>
    /// Gets the parameter assigned to a MIDI controller.
    /// </summary>
    /// <param name="busIndex">The index of the event bus.</param>
    /// <param name="channel">The MIDI channel.</param>
    /// <param name="midiControllerNumber">The MIDI controller number.</param>
    /// <param name="parameterId">When this method returns <see langword="true"/>, contains the identifier of the assigned parameter.</param>
    /// <returns><see langword="true"/> if a parameter is assigned; otherwise, <see langword="false"/>. The default implementation returns <see langword="false"/>.</returns>
    protected virtual bool TryGetMidiControllerAssignment(int busIndex, short channel, ControllerNumber midiControllerNumber, out uint parameterId)
    {
        parameterId = 0;
        return false;
    }
    /// <summary>
    /// Opens the about box.
    /// </summary>
    /// <param name="onlyCheck">If <see langword="true"/>, only checks whether an about box is supported.</param>
    /// <returns><see langword="true"/> if supported (and opened); otherwise, <see langword="false"/>. The default implementation returns <see langword="false"/>.</returns>
    protected virtual bool TryOpenAboutBox(bool onlyCheck) => false;
    /// <summary>
    /// Opens the help.
    /// </summary>
    /// <param name="onlyCheck">If <see langword="true"/>, only checks whether help is supported.</param>
    /// <returns><see langword="true"/> if supported (and opened); otherwise, <see langword="false"/>. The default implementation returns <see langword="false"/>.</returns>
    protected virtual bool TryOpenHelp(bool onlyCheck) => false;

    /// <summary>
    /// Called when the host selects a different unit.
    /// </summary>
    /// <param name="before">The previously selected unit, or <see langword="null"/> if no unit has been selected.</param>
    /// <param name="after">The newly selected unit.</param>
    protected virtual void OnUnitSelected(IAudioUnit? before, IAudioUnit after) { }

    /// <summary>
    /// Gets the unit assigned to a bus and channel.
    /// </summary>
    /// <param name="type">The media type of the bus.</param>
    /// <param name="dir">The direction of the bus.</param>
    /// <param name="busIndex">The index of the bus.</param>
    /// <param name="channel">The channel index.</param>
    /// <param name="unitId">When this method returns <see langword="true"/>, contains the identifier of the assigned unit.</param>
    /// <returns><see langword="true"/> if a unit is assigned; otherwise, <see langword="false"/>. The default implementation returns <see langword="false"/>.</returns>
    protected virtual bool TryGetUnitByBus(MediaType type, BusDirection dir, int busIndex, int channel, out int unitId)
    {
        unitId = default;
        return false;
    }

    /// <summary>
    /// Receives preset data for a program of a program list or a unit.
    /// </summary>
    /// <param name="listOrUnitId">The identifier of the program list or the unit.</param>
    /// <param name="programIndex">The index of the program.</param>
    /// <param name="data">The stream to read the preset data from.</param>
    /// <returns><see langword="true"/> if the data was accepted; otherwise, <see langword="false"/>. The default implementation returns <see langword="false"/>.</returns>
    protected virtual bool TrySetUnitProgramData(int listOrUnitId, int programIndex, IBStream data) => false;

    /// <summary>
    /// Gets the knob mode set by the host.
    /// </summary>
    protected KnobMode HostKnobMode { get; private set; }

    /// <summary>
    /// Creates a new message by the host, to be sent with <see cref="AudioPluginBase.SendMessage(IMessage)"/>.
    /// </summary>
    /// <returns>A reference to the new message. Make sure to dispose it.</returns>
    /// <exception cref="InvalidOperationException">The host failed to create the message.</exception>
    protected ComRef<IMessage> CreateMessage()
    {
        return Host.CreateInstance<IMessage>(out var message)
            ? message
            : throw new InvalidOperationException("Failed to create the message.");
    }

    /// <summary>
    /// Notifies the host that editing of a parameter begins.
    /// </summary>
    /// <param name="parameterId">The identifier of the parameter.</param>
    /// <exception cref="InvalidOperationException">The component handler has not been set by the host.</exception>
    public void BeginEdit(uint parameterId)
    {
        _handler?.Value.BeginEdit(parameterId).ThrowIfFailed();
    }

    /// <summary>
    /// Notifies the host that editing of a parameter ends.
    /// </summary>
    /// <param name="parameterId">The identifier of the parameter.</param>
    /// <exception cref="InvalidOperationException">The component handler has not been set by the host.</exception>
    public void EndEdit(uint parameterId)
    {
        _handler?.Value.EndEdit(parameterId).ThrowIfFailed();
    }

    /// <summary>
    /// Notifies the host that a parameter value has been changed.
    /// Call this between <see cref="BeginEdit(uint)"/> and <see cref="EndEdit(uint)"/>.
    /// </summary>
    /// <param name="parameterId">The identifier of the parameter.</param>
    /// <param name="normalizedValue">The new normalized value.</param>
    /// <exception cref="InvalidOperationException">The component handler has not been set by the host.</exception>
    public void PerformEdit(uint parameterId, double normalizedValue)
    {
        _handler?.Value.PerformEdit(parameterId, normalizedValue).ThrowIfFailed();
    }

    /// <summary>
    /// Requests the host to restart the component, for example to re-read parameter values.
    /// </summary>
    /// <param name="flags">The reasons of the restart.</param>
    /// <exception cref="InvalidOperationException">The component handler has not been set by the host.</exception>
    public void RestartComponent(RestartFlags flags)
    {
        _handler?.Value.RestartComponent(flags).ThrowIfFailed();
    }

    /// <summary>
    /// Notifies the host that a group of parameter edits begins.
    /// Has no effect if the host does not support <see cref="IComponentHandler2"/>.
    /// </summary>
    public void BeginGroupEdit()
    {
        _handler2?.Value.StartGroupEdit().ThrowIfFailed();
    }

    /// <summary>
    /// Notifies the host that a group of parameter edits ends.
    /// Has no effect if the host does not support <see cref="IComponentHandler2"/>.
    /// </summary>
    public void EndGroupEdit()
    {
        _handler2?.Value.FinishGroupEdit().ThrowIfFailed();
    }

    /// <summary>
    /// Notifies the host whether the plugin state has unsaved changes.
    /// Has no effect if the host does not support <see cref="IComponentHandler2"/>.
    /// </summary>
    /// <param name="state"><see langword="true"/> if there are unsaved changes; otherwise, <see langword="false"/>.</param>
    public void SetDirty(bool state)
    {
        _handler2?.Value.SetDirty(state).ThrowIfFailed();
    }

    /// <inheritdoc />
    /// <remarks>Releases the component handler. Call the base implementation when overriding.</remarks>
    protected override void Terminate()
    {
        _handler?.Dispose();
        _handler2?.Dispose();
        _handler = null;
        _handler2 = null;
    }

    ComRef<IPlugView>? IEditController.CreateView(string name) => CreateView(name).Retain();

    HResult IEditController.SetState(IBStream state)
    {
        SetState(state);
        return HResult.Ok;
    }

    HResult IEditController.GetState(IBStream state)
    {
        GetState(state);
        return HResult.Ok;
    }

    HResult IEditController.SetComponentState(IBStream state)
    {
        SetComponentState(state);
        return HResult.Ok;
    }

    HResult IEditController.SetComponentHandler(IComponentHandler handler)
    {
        var previousHandler = _handler;
        var previousHandler2 = _handler2;
        _handler = handler.Retain();
        handler.TryQueryInterface(out _handler2);
        previousHandler?.Dispose();
        previousHandler2?.Dispose();
        return HResult.Ok;
    }

    HResult IEditController2.SetKnobMode(KnobMode mode)
    {
        HostKnobMode = mode;
        return HResult.Ok;
    }

    HResult IEditController2.OpenAboutBox(bool onlyCheck) => HResult.FromBool(TryOpenAboutBox(onlyCheck));

    HResult IEditController2.OpenHelp(bool onlyCheck) => HResult.FromBool(TryOpenHelp(onlyCheck));

    HResult IMidiMapping.GetMidiControllerAssignment(int busIndex, short channel, ControllerNumber midiControllerNumber, out uint id)
    {
        return HResult.FromBool(TryGetMidiControllerAssignment(busIndex, channel, midiControllerNumber, out id));
    }

    HResult IMidiMapping2.GetMidi1ControllerAssignments(BusDirection direction, Span<Midi1ControllerParamIdAssignment> list)
    {
        GetControllerAssignments(direction).CopyTo(list);
        return HResult.Ok;
    }

    HResult IMidiMapping2.GetMidi2ControllerAssignments(BusDirection direction, Span<Midi2ControllerParamIdAssignment> list)
    {
        GetMidi2ControllerAssignments(direction).CopyTo(list);
        return HResult.Ok;
    }

    uint IMidiMapping2.GetNumMidi1ControllerAssignments(BusDirection direction)
    {
        return (uint)GetControllerAssignments(direction).Length;
    }

    uint IMidiMapping2.GetNumMidi2ControllerAssignments(BusDirection direction)
    {
        return (uint)GetMidi2ControllerAssignments(direction).Length;
    }

    int IEditController.GetParameterCount() => Parameters.GetAll().Length;

    HResult IEditController.GetParameterInfo(int paramIndex, out ParameterInfo info)
    {
        var parameters = Parameters.GetAll();
        if (parameters.Length <= (uint)paramIndex)
        {
            info = default;
            return HResult.InvalidArgument;
        }

        info = parameters[paramIndex].ParameterInfo;
        return HResult.True;
    }

    HResult IEditController.SetParamNormalized(uint id, double value)
    {
        if (Parameters.TryGetById(id, out var parameter))
        {
            parameter.NormalizedValue = value;
            return HResult.True;
        }

        return HResult.False;
    }
    double IEditController.GetParamNormalized(uint id)
    {
        return Parameters.TryGetById(id, out var parameter) ? parameter.NormalizedValue : 0.0;
    }

    HResult IEditController.GetParamStringByValue(uint id, double valueNormalized, out string text)
    {
        if (Parameters.TryGetById(id, out var parameter))
        {
            text = parameter.ToStringValue(valueNormalized);
            return HResult.True;
        }

        text = "";
        return HResult.False;
    }
    HResult IEditController.GetParamValueByString(uint id, string text, out double valueNormalized)
    {
        if (Parameters.TryGetById(id, out var parameter))
        {
            return HResult.FromBool(parameter.TryParseValue(text, out valueNormalized));
        }

        valueNormalized = 0;
        return HResult.False;
    }

    double IEditController.NormalizedParamToPlain(uint id, double valueNormalized)
    {
        return Parameters.TryGetById(id, out var parameter) ? parameter.NormalizedToPlain(valueNormalized) : 0.0;
    }

    double IEditController.PlainParamToNormalized(uint id, double plainValue)
    {
        return Parameters.TryGetById(id, out var parameter) ? parameter.PlainToNormalized(plainValue) : 0.0;
    }

    int IUnitInfo.GetUnitCount() => Units.GetAll().Length;

    HResult IUnitInfo.GetUnitInfo(int unitIndex, out UnitInfo info)
    {
        var units = Units.GetAll();
        if (units.Length <= (uint)unitIndex)
        {
            info = default;
            return HResult.InvalidArgument;
        }

        info = units[unitIndex].UnitInfo;
        return HResult.True;
    }

    int IUnitInfo.GetProgramListCount() => ProgramLists.GetAll().Length;

    HResult IUnitInfo.GetProgramListInfo(int listIndex, out ProgramListInfo info)
    {
        var programList = ProgramLists.GetAll();
        if (programList.Length <= (uint)listIndex)
        {
            info = default;
            return HResult.InvalidArgument;
        }

        info = programList[listIndex].Info;
        return HResult.True;
    }

    HResult IUnitInfo.GetProgramName(int listId, int programIndex, out string name)
    {
        if (ProgramLists.TryGetById(listId, out var programList))
        {
            return HResult.FromBool(programList.TryGetProgramName(programIndex, out name));
        }

        name = "";
        return HResult.False;
    }

    HResult IUnitInfo.GetProgramInfo(int listId, int programIndex, string attributeId, out string attributeValue)
    {
        if (ProgramLists.TryGetById(listId, out var programList) &&
            programList.TryGetProgramInfo(programIndex, attributeId, out attributeValue))
        {
            return HResult.True;
        }

        attributeValue = "";
        return HResult.False;
    }

    HResult IUnitInfo.HasProgramPitchNames(int listId, int programIndex)
    {
        return HResult.FromBool(ProgramLists.TryGetById(listId, out var programList) &&
            programList.HasProgramPitchNames(programIndex));
    }

    HResult IUnitInfo.GetProgramPitchName(int listId, int programIndex, short midiPitch, out string name)
    {
        if (ProgramLists.TryGetById(listId, out var programList) &&
            programList.TryGetProgramPitchName(programIndex, midiPitch, out name))
        {
            return HResult.True;
        }

        name = "";
        return HResult.False;
    }

    int IUnitInfo.GetSelectedUnit() => _selectedUnit?.UnitId ?? 0;

    HResult IUnitInfo.SelectUnit(int unitId)
    {
        if (!Units.TryGetById(unitId, out var newUnit))
            return HResult.False;

        if (_selectedUnit != newUnit)
        {
            var before = _selectedUnit;
            _selectedUnit = newUnit;
            OnUnitSelected(before, newUnit);
        }

        return HResult.True;
    }

    HResult IUnitInfo.GetUnitByBus(MediaType type, BusDirection dir, int busIndex, int channel, out int unitId)
    {
        return HResult.FromBool(TryGetUnitByBus(type, dir, busIndex, channel, out unitId));
    }

    HResult IUnitInfo.SetUnitProgramData(int listOrUnitId, int programIndex, IBStream data)
    {
        return HResult.FromBool(TrySetUnitProgramData(listOrUnitId, programIndex, data));
    }
}

/// <summary>
/// Represents a read-only collection whose elements can be enumerated in order and looked up by identifier.
/// </summary>
/// <typeparam name="TKey">The identifier type.</typeparam>
/// <typeparam name="TValue">The element type.</typeparam>
public interface IContainer<TKey, TValue>
    where TKey : notnull
{
    /// <summary>
    /// Gets all elements in order.
    /// </summary>
    /// <returns>All elements.</returns>
    ReadOnlySpan<TValue> GetAll();

    /// <summary>
    /// Gets the element with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier.</param>
    /// <param name="value">When this method returns <see langword="true"/>, contains the element.</param>
    /// <returns><see langword="true"/> if the element exists; otherwise, <see langword="false"/>.</returns>
    bool TryGetById(TKey id, [NotNullWhen(true)] out TValue? value);
}

/// <summary>
/// Represents implementation of <see cref="IContainer{TKey, TValue}"/>.
/// </summary>
/// <typeparam name="TKey">The identifier type.</typeparam>
/// <typeparam name="TValue">The element type.</typeparam>
public class Container<TKey, TValue> : IContainer<TKey, TValue>, IEnumerable<TValue>
    where TKey : notnull
{
    private readonly List<TValue> _values = [];
    private readonly Dictionary<TKey, TValue> _valueMap = [];

    /// <summary>
    /// Gets the number of elements contained in the container.
    /// </summary>
    public int Count => _values.Count;

    /// <summary>
    /// Adds the specified key and value to the container.
    /// </summary>
    /// <param name="key">The key of the element to add.</param>
    /// <param name="value">The value of the element to add.</param>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> or <paramref name="value"/> is null.</exception>
    public void Add(TKey key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(value);

        _valueMap.Add(key, value);
        _values.Add(value);
    }

    /// <inheritdoc />
    public ReadOnlySpan<TValue> GetAll() => CollectionsMarshal.AsSpan(_values);

    /// <inheritdoc />
    public bool TryGetById(TKey id, [NotNullWhen(true)] out TValue? value) => _valueMap.TryGetValue(id, out value!);

    /// <inheritdoc />
    public IEnumerator<TValue> GetEnumerator() => ((IEnumerable<TValue>)_values).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
