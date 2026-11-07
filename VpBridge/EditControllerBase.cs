using System.Diagnostics.CodeAnalysis;

namespace VpBridge;

public abstract class EditControllerBase : AudioPluginBase, IEditController, IEditController2, IMidiMapping, IMidiMapping2, IUnitInfo
{
    private ComRef<IComponentHandler>? _handler = null;
    private ComRef<IComponentHandler2>? _handler2 = null;
    private IAudioUnit? _selectedUnit;

    protected abstract IContainer<uint, IAudioParameter> Parameters { get; }
    protected abstract IContainer<int, IAudioProgramList> ProgramLists { get; }
    protected abstract IContainer<int, IAudioUnit> Units { get; }

    protected virtual void SetState(IBStream state) { }
    protected virtual void GetState(IBStream state) { }
    protected virtual void SetComponentState(IBStream state) { }
    protected virtual IPlugView? CreateView(string name) => null;

    protected virtual ReadOnlySpan<Midi1ControllerParamIdAssignment> GetControllerAssignments(BusDirection direction) => [];
    protected virtual ReadOnlySpan<Midi2ControllerParamIdAssignment> GetMidi2ControllerAssignments(BusDirection direction) => [];
    protected virtual bool TryGetMidiControllerAssignment(int busIndex, short channel, ControllerNumber midiControllerNumber, out uint parameterId)
    {
        parameterId = 0;
        return false;
    }
    protected virtual bool TryOpenAboutBox(bool onlyCheck) => false;
    protected virtual bool TryOpenHelp(bool onlyCheck) => false;

    protected virtual void OnUnitSelected(IAudioUnit? before, IAudioUnit after) { }

    protected virtual bool TryGetUnitByBus(MediaType type, BusDirection dir, int busIndex, int channel, out int unitId)
    {
        unitId = default;
        return false;
    }

    protected virtual bool TrySetSetUnitProgramData(int listOrUnitId, int programIndex, IBStream data) => false;

    protected KnobMode HostKnobMode { get; private set; }

    protected ComRef<IMessage> CreateMessage()
    {
        return Host.CreateInstance<IMessage>(out var message)
            ? message
            : throw new InvalidOperationException("Failed to create the message.");
    }

    protected void BeginEdit(uint parameterId)
    {
        if (_handler is null) throw new InvalidOperationException("The object is not initialized.");
        _handler.Value.BeginEdit(parameterId).ThrowIfFailed();
    }

    protected void EndEdit(uint parameterId)
    {
        if (_handler is null) throw new InvalidOperationException("The object is not initialized.");
        _handler.Value.EndEdit(parameterId).ThrowIfFailed();
    }

    protected void PerformEdit(uint parameterId, double normalizedValue)
    {
        if (_handler is null) throw new InvalidOperationException("The object is not initialized.");
        _handler.Value.PerformEdit(parameterId, normalizedValue).ThrowIfFailed();
    }

    protected void BeginGroupEdit()
    {
        _handler2?.Value.StartGroupEdit().ThrowIfFailed();
    }

    protected void EndGroupEdit()
    {
        _handler2?.Value.FinishGroupEdit().ThrowIfFailed();
    }

    protected void SetDirty(bool state)
    {
        _handler2?.Value.SetDirty(state).ThrowIfFailed();
    }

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
        _handler = handler.Retain();
        handler.TryQueryInterface(out _handler2);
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
        return HResult.FromBool(TrySetSetUnitProgramData(listOrUnitId, programIndex, data));
    }
}

public interface IContainer<TKey, TValue>
{
    ReadOnlySpan<TValue> GetAll();
    bool TryGetById(TKey id, [NotNullWhen(true)] out TValue? value);
}
