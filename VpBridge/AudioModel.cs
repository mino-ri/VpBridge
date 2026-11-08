using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VpBridge;

/// <summary>
/// Represents a root unit.
/// </summary>
/// <param name="controller">Parent <see cref="EditControllerBase"/>.</param>
/// <param name="name">Unit name.</param>
/// <param name="programListId">Id of program list used in unit. (<see cref="UnitInfo.NoProgramListId"/> for no programs)</param>
public class AudioModel(EditControllerBase? controller, string name, int programListId = UnitInfo.NoProgramListId)
    : AudioUnit(UnitInfo.RootUnitId, name, null, programListId),
    IContainer<uint, IAudioParameter>, IContainer<int, IAudioUnit>, IContainer<int, IAudioProgramList>
{
    private readonly List<AudioParameter> _parameters = [];
    private readonly Dictionary<uint, AudioParameter> _parameterMap = [];
    private readonly List<AudioUnit> _units = [];
    private readonly Dictionary<int, AudioUnit> _unitMap = [];

    private readonly EditControllerBase? _controller = controller;

    private int StateSize => _parameters.Count * Unsafe.SizeOf<StateEntry>();

    public virtual void LoadState(IBStream state)
    {
        state.Tell(out var currentPosition).ThrowIfFailed();
        long endPosition = 0;
        state.Seek(0, StreamSeekMode.End, new(ref endPosition)).ThrowIfFailed();
        state.Seek(currentPosition, StreamSeekMode.Set, default);

        var size = checked((int)((endPosition - currentPosition) / Unsafe.SizeOf<StateEntry>()));
        Span<StateEntry> entrySpan = size > 16 ? new StateEntry[size] : stackalloc StateEntry[size];
        var span = MemoryMarshal.AsBytes(entrySpan);

        var totalRead = 0;
        while (totalRead < span.Length)
        {
            var read = 0;
            state.Read(span[totalRead..], new(ref read)).ThrowIfFailed();
            totalRead += read;
        }

        foreach (var entry in entrySpan)
        {
            if (_parameterMap.TryGetValue(entry.ParameterId, out var parameter))
            {
                ((IAudioParameter)parameter).NormalizedValue = entry.Value;
            }
        }
    }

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
            span = span[written..];
        }
    }

    internal void AddParameter(AudioParameter parameter)
    {
        _parameterMap.Add(parameter.ParameterId, parameter);
        _parameters.Add(parameter);
    }

    public void BeginEdit(AudioParameter parameter)
    {
        _controller?.BeginEdit(parameter.ParameterId);
    }

    public void PreferEdit(AudioParameter parameter, double normalizedValue)
    {
        _controller?.PerformEdit(parameter.ParameterId, normalizedValue);
    }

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

    [StructLayout(LayoutKind.Sequential)]
    private struct StateEntry
    {
        public double Value;
        public uint ParameterId;
    }
}
