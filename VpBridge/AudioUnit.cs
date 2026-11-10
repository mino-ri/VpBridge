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
/// Represents implementation of <see cref="IAudioUnit"/> for <see cref="VpBridge.AudioModel"/>.
/// The unit is registered to <see cref="AudioModel"/> when constructed.
/// </summary>
public class AudioUnit : IAudioUnit, IContainer<uint, IAudioParameter>
{
    private readonly List<AudioParameter> _parameters = [];
    private readonly Dictionary<uint, AudioParameter> _parameterMap = [];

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
    /// </summary>
    /// <param name="state">The stream to read from.</param>
    public virtual void LoadState(IBStream state)
    {
        var entrySpan = state.ReadAll(stackalloc StateEntry[21]);
        foreach (var entry in entrySpan)
        {
            if (double.IsFinite(entry.Value) && _parameterMap.TryGetValue(entry.ParameterId, out var parameter))
            {
                ((IAudioParameter)parameter).NormalizedValue = entry.Value;
            }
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

        state.WriteAll(entrySpan);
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
}
