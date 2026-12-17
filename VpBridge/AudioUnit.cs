using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace VpBridge;

/// <summary>
/// Represents an audio unit for <see cref="EditControllerBase"/>.
/// </summary>
public interface IAudioUnit
{
    /// <summary>
    /// Unit Identifier. If the unit is a root, <see cref="UnitInfo.RootUnitId"/>.
    /// </summary>
    int UnitId { get; }

    /// <summary>
    /// Unit Description.
    /// </summary>
    UnitInfo UnitInfo { get; }
}

/// <summary>
/// Notifies clients that <see cref="IAudioParameter.NormalizedValue"/> or <see cref="IAudioParameter.PlainValue"/> in this unit is changed.
/// </summary>
public interface INotifyParameterValueChanged
{
    /// <summary>
    /// Occurs when <see cref="IAudioParameter.NormalizedValue"/> or <see cref="IAudioParameter.PlainValue"/> in this unit is changed.
    /// </summary>
    public event UnitParameterChangedEventHandler? ParameterValueChanged;
}

/// <summary>
/// Represents a single parameter change in <see cref="UnitParameterChangedEventHandler"/>. 
/// </summary>
public struct ParameterValueChange
{
    /// <summary>
    /// <see cref="AudioParameter"/> its value has been changed.
    /// </summary>
    public AudioParameter Sender;

    /// <summary>
    /// Normalized value after the change.
    /// </summary>
    public double NormalizedValue;
}

/// <summary>
/// Delegate type for <see cref="AudioUnit.ParameterValueChanged"/>.
/// </summary>
/// <param name="valueChanges">All parameter changes within the aggregation period.</param>
public delegate void UnitParameterChangedEventHandler(ReadOnlySpan<ParameterValueChange> valueChanges);

/// <summary>
/// Represents implementation of <see cref="IAudioUnit"/> for <see cref="VpBridge.AudioModel"/>.
/// The unit is registered to <see cref="AudioModel"/> when constructed.
/// </summary>
public class AudioUnit : IAudioUnit, IContainer<uint, IAudioParameter>, INotifyParameterValueChanged
{
    private readonly List<AudioParameter> _parameters = [];
    private readonly Dictionary<uint, AudioParameter> _parameterMap = [];
    private readonly ParameterValueChange[] _parameterValueChanges = new ParameterValueChange[128];
    private int _parameterChangedCount;
    private bool _aggregatingParameterChanged;
    
    /// <inheritdoc />
    public int UnitId => UnitInfo.Id;

    /// <inheritdoc />
    public UnitInfo UnitInfo { get; }

    /// <summary>
    /// Parent Unit. If this is a root, null.
    /// </summary>
    public AudioUnit? Parent { get; }

    /// <summary>
    /// Root Unit.
    /// </summary>
    public AudioModel AudioModel { get; }

    /// <summary>
    /// Occurs when <see cref="IAudioParameter.NormalizedValue"/> or <see cref="IAudioParameter.PlainValue"/> in this unit is changed.
    /// </summary>
    public event UnitParameterChangedEventHandler? ParameterValueChanged;

    /// <summary>
    /// Initializes a new unit and registers it to the root unit.
    /// </summary>
    /// <param name="unitId">Unit Identifier.</param>
    /// <param name="name">Unit name.</param>
    /// <param name="parent">Parent unit. If this is root, null.</param>
    /// <param name="programListId">Id of program list used in unit. (<see cref="UnitInfo.NoProgramListId"/> for no programs)</param>
    /// <exception cref="ArgumentNullException"><paramref name="parent"/> is null and this object does not inherit from <see cref="VpBridge.AudioModel"/>.</exception>
    /// <exception cref="ArgumentException">A unit with the same <paramref name="unitId"/> is already registered.</exception>
    public AudioUnit(int unitId, string name, AudioUnit? parent, int programListId = UnitInfo.NoProgramListId)
    {
        if (parent is null && this is not AudioModel _)
            throw new ArgumentNullException(nameof(parent), $"{nameof(parent)} cannot be null if the object does not inherit from AudioModel.");

        Parent = parent;
        AudioModel = parent?.AudioModel ?? (AudioModel)this;
        UnitInfo = new()
        {
            Id = unitId,
            Name = name,
            ParentUnitId = parent?.UnitId ?? UnitInfo.NoParentUnitId,
            ProgramListId = programListId,
        };
        AudioModel.AddUnit(this);
    }

    /// <summary>
    /// Reads parameter values from a stream written by <see cref="SaveState(IBStream)"/>, from the current position to the end.
    /// Entries with unknown parameter identifiers or non-finite values are ignored.
    /// Values are applied without notifying the host.
    /// Changing the value of <see cref="ProgramChangeAudioParameter"/> does not apply the program while loading.
    /// </summary>
    /// <param name="state">The stream to read from.</param>
    public virtual void LoadState(IBStream state)
    {
        Span<int> lengthSpan = stackalloc int[1];
        state.ReadBlock(lengthSpan);
        var length = lengthSpan[0];
        Span<StateEntry> entrySpan = length <= 21 ? stackalloc StateEntry[length] : new StateEntry[length];
        state.ReadBlock(entrySpan);
        var wasLoadingState = AudioModel.IsLoadingState;
        AudioModel.IsLoadingState = true;
        try
        {
            foreach (var entry in entrySpan)
            {
                if (double.IsFinite(entry.Value) && _parameterMap.TryGetValue(entry.ParameterId, out var parameter))
                {
                    ((IAudioParameter)parameter).NormalizedValue = entry.Value;
                }
            }
        }
        finally
        {
            AudioModel.IsLoadingState = wasLoadingState;
        }
    }

    /// <summary>
    /// Writes the normalized values of all parameters to a stream.
    /// </summary>
    /// <param name="state">The stream to write to.</param>
    public virtual void SaveState(IBStream state)
    {
        var size = _parameters.Count;
        Span<StateEntry> entrySpan = size > 21 ? new StateEntry[size] : stackalloc StateEntry[size];

        for (var i = 0; i < size; i++)
        {
            var parameter = _parameters[i];
            entrySpan[i] = new()
            {
                ParameterId = parameter.ParameterId,
                Value = ((IAudioParameter)parameter).NormalizedValue,
            };
        }

        state.WriteBlock([entrySpan.Length]);
        state.WriteBlock(entrySpan);
    }

    /// <summary>
    /// Gets the parameter with the specified parameterId.
    /// </summary>
    /// <param name="id">The unit identifier.</param>
    /// <param name="parameter">When this method returns <see langword="true"/>, contains the parameter.</param>
    /// <returns><see langword="true"/> if the parameter exists; otherwise, <see langword="false"/>.</returns>
    public bool TryGetParameterById(uint id, [NotNullWhen(true)] out AudioParameter? parameter)
    {
        return _parameterMap.TryGetValue(id, out parameter);
    }

    /// <summary>
    /// Notifies the parameter change.
    /// </summary>
    /// <param name="sender"><see cref="AudioParameter"/> its value has been changed.</param>
    /// <param name="normalizedValue">Normalized value after the change.</param>
    public void OnParameterValueChanged(AudioParameter sender, double normalizedValue)
    {
        if (_aggregatingParameterChanged)
        {
            if (_parameterChangedCount >= _parameterValueChanges.Length)
            {
                ParameterValueChanged?.Invoke(_parameterValueChanges);
                _parameterChangedCount = 0;
            }

            _parameterValueChanges[_parameterChangedCount].Sender = sender;
            _parameterValueChanges[_parameterChangedCount].NormalizedValue = normalizedValue;
            _parameterChangedCount++;
        }
        else
        {
            ParameterValueChanged?.Invoke([new ParameterValueChange
            {
                Sender = sender,
                NormalizedValue = normalizedValue,
            }]);
        }

        Parent?.OnParameterValueChanged(sender, normalizedValue);
    }

    /// <summary>
    /// Begins aggregation to the parameter change event.
    /// </summary>
    /// <returns>
    /// If the value changes completes immediately, dispose this object after the all values has been changed.
    /// Otherwise, call <see cref="EndAggregateEvent"/> later.
    /// </returns>
    public virtual EventAggregation BeginAggregateEvent()
    {
        _aggregatingParameterChanged = true;
        _parameterChangedCount = 0;
        return new(this);
    }

    /// <summary>
    /// Ends aggregation to the parameter change event.
    /// If there is any parameter changes, <see cref="ParameterValueChanged"/> occurs.
    /// </summary>
    public virtual void EndAggregateEvent()
    {
        _aggregatingParameterChanged = false;
        if (_parameterChangedCount > 0 && ParameterValueChanged is { })
        {
            ParameterValueChanged(_parameterValueChanges.AsSpan()[.._parameterChangedCount]);
        }

        _parameterChangedCount = 0;
    }

    internal void AddParameter(AudioParameter parameter)
    {
        _parameterMap.Add(parameter.ParameterId, parameter);
        _parameters.Add(parameter);
        Parent?.AddParameter(parameter);
    }

    ReadOnlySpan<IAudioParameter> IContainer<uint, IAudioParameter>.GetAll()
    {
        return CollectionsMarshal.AsSpan(_parameters);
    }

    bool IContainer<uint, IAudioParameter>.TryGetById(uint id, [NotNullWhen(true)] out IAudioParameter? value)
    {
        if (_parameterMap.TryGetValue(id, out var parameter))
        {
            value = parameter;
            return true;
        }

        value = default;
        return false;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct StateEntry
    {
        public double Value;
        public uint ParameterId;
    }

    /// <summary>
    /// When disposing, calls <see cref="EndAggregateEvent"/>.
    /// </summary>
    public ref struct EventAggregation(AudioUnit audioUnit)
    {
        /// <summary>
        /// Calls <see cref="EndAggregateEvent"/>.
        /// </summary>
        public readonly void Dispose()
        {
            audioUnit.EndAggregateEvent();
        }
    }
}
