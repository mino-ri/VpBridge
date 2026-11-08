using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VpBridge;

/// <summary>
/// Represents a root unit that holds all parameters and units of a plugin.
/// An instance is created for each of the edit controller and the audio processor.
/// </summary>
/// <param name="controller">Parent <see cref="EditControllerBase"/>. Null if this is used by the audio processor.</param>
/// <param name="name">Unit name.</param>
/// <param name="programListId">Id of program list used in unit. (<see cref="UnitInfo.NoProgramListId"/> for no programs)</param>
public class AudioModel(string name, int programListId = UnitInfo.NoProgramListId)
    : AudioUnit(UnitInfo.RootUnitId, name, null, programListId),
    IContainer<uint, IAudioParameter>, IContainer<int, IAudioUnit>, IContainer<int, IAudioProgramList>
{
    private readonly List<AudioParameter> _parameters = [];
    private readonly Dictionary<uint, AudioParameter> _parameterMap = [];
    private readonly List<AudioUnit> _units = [];
    private readonly Dictionary<int, AudioUnit> _unitMap = [];
    private EditControllerBase? _controller;

    /// <summary>
    /// Reads parameter values from a stream written by <see cref="SaveState(IBStream)"/>, from the current position to the end.
    /// Entries with unknown parameter identifiers or non-finite values are ignored.
    /// Values are applied without notifying the host.
    /// </summary>
    /// <param name="state">The stream to read from.</param>
    public virtual void LoadState(IBStream state)
    {
        state.Tell(out var currentPosition).ThrowIfFailed();
        long endPosition = 0;
        state.Seek(0, StreamSeekMode.End, new(ref endPosition)).ThrowIfFailed();
        state.Seek(currentPosition, StreamSeekMode.Set, default).ThrowIfFailed();

        var size = checked((int)((endPosition - currentPosition) / Unsafe.SizeOf<StateEntry>()));
        Span<StateEntry> entrySpan = size > 16 ? new StateEntry[size] : stackalloc StateEntry[size];
        var span = MemoryMarshal.AsBytes(entrySpan);

        var totalRead = 0;
        while (totalRead < span.Length)
        {
            var read = 0;
            state.Read(span[totalRead..], new(ref read)).ThrowIfFailed();
            if (read <= 0) break;
            totalRead += read;
        }

        foreach (var entry in entrySpan[..(totalRead / Unsafe.SizeOf<StateEntry>())])
        {
            if (!double.IsFinite(entry.Value)) continue;

            if (_parameterMap.TryGetValue(entry.ParameterId, out var parameter))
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
        Span<StateEntry> entrySpan = size > 16 ? new StateEntry[size] : stackalloc StateEntry[size];
        var span = MemoryMarshal.AsBytes(entrySpan);

        for (var i = 0; i < size; i++)
        {
            var parameter = _parameters[i];
            entrySpan[i] = new()
            {
                ParameterId = parameter.ParameterId,
                Value = ((IAudioParameter)parameter).NormalizedValue,
            };
        }

        while (span.Length > 0)
        {
            var written = 0;
            state.Write(span, new NullableRef<int>(ref written)).ThrowIfFailed();
            if (written <= 0) break;
            span = span[written..];
        }
    }

    internal void AddParameter(AudioParameter parameter)
    {
        _parameterMap.Add(parameter.ParameterId, parameter);
        _parameters.Add(parameter);
    }

    internal void AddUnit(AudioUnit unit)
    {
        _unitMap.Add(unit.UnitId, unit);
        _units.Add(unit);
    }

    internal void SetController(EditControllerBase? controller)
    {
        _controller = controller;
    }

    /// <summary>
    /// Notifies the host that editing of a parameter begins. Has no effect if this has no edit controller.
    /// </summary>
    /// <param name="parameter">The parameter to edit.</param>
    public void BeginEdit(AudioParameter parameter)
    {
        _controller?.BeginEdit(parameter.ParameterId);
    }

    /// <summary>
    /// Notifies the host that a parameter value has been changed. Has no effect if this has no edit controller.
    /// </summary>
    /// <param name="parameter">The changed parameter.</param>
    /// <param name="normalizedValue">The new normalized value.</param>
    public void PerformEdit(AudioParameter parameter, double normalizedValue)
    {
        _controller?.PerformEdit(parameter.ParameterId, normalizedValue);
    }

    /// <summary>
    /// Notifies the host that editing of a parameter ends. Has no effect if this has no edit controller.
    /// </summary>
    /// <param name="parameter">The edited parameter.</param>
    public void EndEdit(AudioParameter parameter)
    {
        _controller?.EndEdit(parameter.ParameterId);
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

    ReadOnlySpan<IAudioUnit> IContainer<int, IAudioUnit>.GetAll()
    {
        return CollectionsMarshal.AsSpan(_units);
    }

    bool IContainer<int, IAudioUnit>.TryGetById(int id, [NotNullWhen(true)] out IAudioUnit? value)
    {
        if (_unitMap.TryGetValue(id, out var parameter))
        {
            value = parameter;
            return true;
        }

        value = default;
        return false;
    }

    // TODO: 実装
    ReadOnlySpan<IAudioProgramList> IContainer<int, IAudioProgramList>.GetAll()
    {
        throw new NotImplementedException();
    }

    // TODO: 実装
    bool IContainer<int, IAudioProgramList>.TryGetById(int id, [NotNullWhen(true)] out IAudioProgramList? value)
    {
        throw new NotImplementedException();
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct StateEntry
    {
        public double Value;
        public uint ParameterId;
    }
}
