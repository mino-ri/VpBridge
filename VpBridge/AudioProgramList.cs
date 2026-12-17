namespace VpBridge;

/// <summary>
/// Represents a program list for <see cref="EditControllerBase"/>.
/// </summary>
public interface IAudioProgramList
{
    /// <summary>
    /// Program list identifier.
    /// </summary>
    int ProgramListId { get; }

    /// <summary>
    /// Program list description.
    /// </summary>
    ref readonly ProgramListInfo Info { get; }

    /// <summary>
    /// Gets the name of a program.
    /// </summary>
    /// <param name="programIndex">The index of the program.</param>
    /// <param name="name">When this method returns <see langword="true"/>, contains the program name.</param>
    /// <returns><see langword="true"/> if the program exists; otherwise, <see langword="false"/>.</returns>
    bool TryGetProgramName(int programIndex, out string name);

    /// <summary>
    /// Determines whether a program has pitch names.
    /// </summary>
    /// <param name="programIndex">The index of the program.</param>
    /// <returns><see langword="true"/> if the program has pitch names; otherwise, <see langword="false"/>.</returns>
    bool HasProgramPitchNames(int programIndex);

    /// <summary>
    /// Gets the name of a MIDI pitch in a program (for example, the name of a drum sound).
    /// </summary>
    /// <param name="programIndex">The index of the program.</param>
    /// <param name="midiPitch">The MIDI pitch.</param>
    /// <param name="pitchName">When this method returns <see langword="true"/>, contains the pitch name.</param>
    /// <returns><see langword="true"/> if a pitch name exists; otherwise, <see langword="false"/>.</returns>
    bool TryGetProgramPitchName(int programIndex, short midiPitch, out string pitchName);

    /// <summary>
    /// Gets an attribute value of a program.
    /// </summary>
    /// <param name="programIndex">The index of the program.</param>
    /// <param name="attributeId">The identifier of the attribute.</param>
    /// <param name="attributeValue">When this method returns <see langword="true"/>, contains the attribute value.</param>
    /// <returns><see langword="true"/> if the attribute exists; otherwise, <see langword="false"/>.</returns>
    bool TryGetProgramInfo(int programIndex, string attributeId, out string attributeValue);
}

/// <summary>
/// Provides a base implementation of <see cref="IAudioProgramList"/> for <see cref="VpBridge.AudioModel"/>.
/// Each program holds normalized parameter values as a preset.
/// The program list is registered to <see cref="AudioModel"/> when constructed.
/// </summary>
public class AudioProgramList : IAudioProgramList
{
    private readonly ProgramListInfo _info;
    private readonly AudioProgram[] _programs;

    /// <summary>
    /// <see cref="VpBridge.AudioModel"/> containing this program list.
    /// </summary>
    public AudioModel AudioModel { get; }

    /// <inheritdoc />
    public int ProgramListId => Info.Id;

    /// <inheritdoc />
    public ref readonly ProgramListInfo Info => ref _info;

    /// <summary>
    /// Initializes a new program list and registers it to <paramref name="audioModel"/>.
    /// </summary>
    /// <param name="audioModel">The model that contains the program list.</param>
    /// <param name="id">Program list identifier.</param>
    /// <param name="name">Program list name.</param>
    /// <param name="programs">The programs. Must contain one or more elements.</param>
    /// <exception cref="ArgumentNullException"><paramref name="audioModel"/> or <paramref name="programs"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="programs"/> is empty.</exception>
    /// <exception cref="ArgumentException">A program list with the same <paramref name="id"/> is already registered.</exception>
    public AudioProgramList(AudioModel audioModel, int id, string name, AudioProgram[] programs)
    {
        ArgumentNullException.ThrowIfNull(audioModel);
        ArgumentNullException.ThrowIfNull(programs);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(programs.Length);

        _info = new()
        {
            Id = id,
            Name = name,
            ProgramCount = programs.Length,
        };
        _programs = programs;

        AudioModel = audioModel;
        audioModel.AddProgramList(this);
    }

    /// <inheritdoc />
    public bool TryGetProgramName(int programIndex, out string name)
    {
        if ((uint)programIndex < (uint)_programs.Length)
        {
            name = _programs[programIndex].Name;
            return true;
        }

        name = "";
        return false;
    }

    /// <inheritdoc />
    /// <remarks>The default implementation returns <see cref="AudioProgram.HasPitchNames"/> of the program.</remarks>
    public virtual bool HasProgramPitchNames(int programIndex)
    {
        return (uint)programIndex < (uint)_programs.Length &&
            _programs[programIndex].HasPitchNames;
    }

    /// <inheritdoc />
    /// <remarks>The default implementation looks up <see cref="AudioProgram.PitchNames"/> of the program.</remarks>
    public virtual bool TryGetProgramPitchName(int programIndex, short midiPitch, out string pitchName)
    {
        if ((uint)programIndex < (uint)_programs.Length)
        {
            var program = _programs[programIndex];
            if (program.HasPitchNames && program.PitchNames.TryGetValue((byte)midiPitch, out var name) && name is { })
            {
                pitchName = name;
                return true;
            }
        }

        pitchName = "";
        return false;
    }

    /// <inheritdoc />
    /// <remarks>The default implementation returns <see langword="false"/>.</remarks>
    public virtual bool TryGetProgramInfo(int programIndex, string attributeId, out string attributeValue)
    {
        attributeValue = "";
        return false;
    }

    /// <summary>
    /// Applies the parameter values of a program to the parameters contained in <paramref name="audioUnit"/> and its descendants,
    /// then requests the host to re-read parameter values by <see cref="AudioModel.RestartComponent(RestartFlags)"/>
    /// with <see cref="RestartFlags.ParamValuesChanged"/>.
    /// </summary>
    /// <param name="programIndex">The index of the program.</param>
    /// <param name="audioUnit">The unit to apply the program to.</param>
    /// <exception cref="ArgumentNullException"><paramref name="audioUnit"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="audioUnit"/> does not belong to <see cref="AudioModel"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="programIndex"/> is out of range.</exception>
    public void ApplyProgram(int programIndex, AudioUnit audioUnit)
    {
        ArgumentNullException.ThrowIfNull(audioUnit);
        if (audioUnit.AudioModel != AudioModel)
            throw new ArgumentException("The unit does not belong to the model of this program list.", nameof(audioUnit));
        if ((uint)programIndex >= (uint)_programs.Length)
            throw new ArgumentOutOfRangeException(nameof(programIndex));

        _programs[programIndex].ApplyParameterValues(audioUnit);
        AudioModel.RestartComponent(RestartFlags.ParamValuesChanged);
    }

    /// <summary>
    /// Replaces the parameter values of a program with data in the format written by <see cref="AudioUnit.SaveState(IBStream)"/>,
    /// from the current position to the end.
    /// Entries with unknown parameter identifiers or non-finite values are ignored.
    /// </summary>
    /// <param name="programIndex">The index of the program.</param>
    /// <param name="data">The stream to read from.</param>
    /// <returns><see langword="true"/> if the data was loaded; <see langword="false"/> if <paramref name="programIndex"/> is out of range.</returns>
    public virtual bool TrySetProgramData(int programIndex, IBStream data)
    {
        if ((uint)programIndex >= (uint)_programs.Length) return false;
        _programs[programIndex].SetParameterValues(data);
        return true;
    }

    /// <summary>
    /// Writes the normalized values of all parameters in the program list to a stream.
    /// </summary>
    /// <param name="programIndex">The index of the program.</param>
    /// <param name="data">The stream to write to.</param>
    /// <returns><see langword="true"/> if the data was written; <see langword="false"/> if <paramref name="programIndex"/> is out of range.</returns>
    public virtual bool TryGetProgramData(int programIndex, IBStream data)
    {
        if ((uint)programIndex >= (uint)_programs.Length) return false;
        _programs[programIndex].GetParameterValues(data);
        return true;
    }
}

/// <summary>
/// Represents the audio program contained in <see cref="AudioProgramList"/>.
/// </summary>
/// <param name="name">Program name.</param>
public class AudioProgram(string name)
{
    private Dictionary<uint, double> _parameterValues = [];
    private Dictionary<byte, string>? _pitchNames;

    /// <summary>
    /// Program name.
    /// </summary>
    public string Name => name;

    /// <summary>
    /// Determines whether a program has pitch names.
    /// </summary>
    public bool HasPitchNames => _pitchNames is { Count: > 0 };

    /// <summary>
    /// Pitch names.
    /// </summary>
    public Dictionary<byte, string> PitchNames => _pitchNames ??= [];

    /// <summary>
    /// Sets the plain value of a parameter in a program.
    /// </summary>
    /// <param name="parameter">The parameter.</param>
    /// <param name="plainValue">The plain value.</param>
    public void Add(AudioParameter parameter, double plainValue)
    {
        _parameterValues.Add(parameter.ParameterId, parameter.PlainToNormalized(plainValue));
    }

    /// <summary>
    /// Sets the current values of parameters in a program.
    /// </summary>
    /// <param name="parameters">The parameters</param>
    public void AddRange(ReadOnlySpan<IAudioParameter> parameters)
    {
        foreach (var parameter in parameters)
        {
            _parameterValues.Add(parameter.ParameterId, parameter.NormalizedValue);
        }
    }

    /// <summary>
    /// Gets or sets the plain value of a parameter in a program.
    /// </summary>
    /// <param name="parameter">The parameter.</param>
    /// <returns>The plain value.</returns>
    public double this[AudioParameter parameter]
    {
        get => parameter.NormalizedToPlain(_parameterValues[parameter.ParameterId]);
        set => _parameterValues[parameter.ParameterId] = parameter.PlainToNormalized(value);
    }

    /// <summary>
    /// Replaces the parameter values of a program with data in the format written by <see cref="AudioUnit.SaveState(IBStream)"/>,
    /// from the current position to the end.
    /// </summary>
    /// <param name="data">The stream to read from.</param>
    public void SetParameterValues(IBStream data)
    {
        _parameterValues.Clear();

        Span<int> lengthSpan = stackalloc int[1];
        data.ReadBlock(lengthSpan);
        var length = lengthSpan[0];
        Span<AudioUnit.StateEntry> entrySpan = length <= 21 ? stackalloc AudioUnit.StateEntry[length] : new AudioUnit.StateEntry[length];
        data.ReadBlock(entrySpan);
        foreach (var entry in entrySpan)
        {
            if (double.IsFinite(entry.Value))
            {
                _parameterValues[entry.ParameterId] = entry.Value;
            }
        }
    }

    /// <summary>
    /// Writes the normalized values of all parameters to a stream.
    /// </summary>
    /// <param name="output">The stream to write to.</param>
    public void GetParameterValues(IBStream output)
    {
        var size = _parameterValues.Count;
        Span<AudioUnit.StateEntry> entrySpan = size > 21 ? new AudioUnit.StateEntry[size] : stackalloc AudioUnit.StateEntry[size];

        var i = 0;
        foreach (var entry in _parameterValues)
        {
            entrySpan[i] = new()
            {
                ParameterId = entry.Key,
                Value = entry.Value,
            };
            i++;
        }

        output.WriteBlock([entrySpan.Length]);
        output.WriteBlock(entrySpan);
    }

    /// <summary>
    /// Applies the parameter values of a program to the parameters contained in <paramref name="audioUnit"/> and its descendants.
    /// Values are applied without notifying the host.
    /// Parameters with <see cref="ParameterFlags.IsProgramChange"/> are not changed, so that applying a program does not select another program.
    /// </summary>
    /// <param name="audioUnit">The unit to apply the program to.</param>
    public void ApplyParameterValues(IContainer<uint, IAudioParameter> audioUnit)
    {
        foreach (var (parameterId, normalizedValue) in _parameterValues)
        {
            if (double.IsFinite(normalizedValue) &&
                audioUnit.TryGetById(parameterId, out var parameter) &&
                !parameter.ParameterInfo.Flags.HasFlag(ParameterFlags.IsProgramChange))
            {
                parameter.NormalizedValue = normalizedValue;
            }
        }
    }
}
