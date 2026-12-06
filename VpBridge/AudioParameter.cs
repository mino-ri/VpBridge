using System.Globalization;

namespace VpBridge;

/// <summary>
/// Represents an audio parameter for <see cref="EditControllerBase"/>.
/// </summary>
public interface IAudioParameter
{
    /// <summary>
    /// Parameter identifier.
    /// </summary>
    uint ParameterId { get; }

    /// <summary>
    /// Parameter description.
    /// </summary>
    ref readonly ParameterInfo ParameterInfo { get; }
    
    /// <summary>
    /// Normalized value [0, 1].
    /// </summary>
    double NormalizedValue { get; set; }

    /// <summary>
    /// Plain value for display and standard usage.
    /// </summary>
    double PlainValue { get; set; }

    /// <summary>
    /// Returns plain representation from a normalized value.
    /// </summary>
    /// <param name="normalizedValue">Normalized value [0, 1].</param>
    /// <returns>Plain representation.</returns>
    double NormalizedToPlain(double normalizedValue);

    /// <summary>
    /// Returns normalized value from a plain representation.
    /// </summary>
    /// <param name="plainValue">Plain representation.</param>
    /// <returns>Normalized value [0, 1].</returns>
    double PlainToNormalized(double plainValue);

    /// <summary>
    /// Returns normalized value from a string representation.
    /// </summary>
    /// <param name="value">String representation.</param>
    /// <param name="normalizedValue">Normalized value [0, 1].</param>
    /// <returns>Whether the parsing was success.</returns>
    bool TryParseValue(string value, out double normalizedValue);

    /// <summary>
    /// Returns string representation from a normalized value.
    /// </summary>
    /// <param name="normalizedValue">Normalized value [0, 1].</param>
    /// <returns>String representation.</returns>
    string ToStringValue(double normalizedValue);
}

/// <summary>
/// Add representations for standard usage to <see cref="IAudioParameter"/>.
/// </summary>
/// <typeparam name="T">Type of plain representation for standard usage.</typeparam>
public interface IAudioParameter<T> : IAudioParameter
{
    /// <summary>
    /// Plain representation for standard usage.
    /// </summary>
    T Value { get; set; }
}

/// <summary>
/// Delegate type for <see cref="AudioParameter.ValueChanged"/>.
/// </summary>
/// <param name="sender"><see cref="AudioParameter"/> its value has been changed.</param>
/// <param name="normalizedValue">Normalized value after the change.</param>
public delegate void ParameterChangedEventHandler(AudioParameter sender, double normalizedValue);

/// <summary>
/// Provides a base implementation of <see cref="IAudioParameter"/> for <see cref="VpBridge.AudioModel"/>.
/// The parameter is registered to <see cref="AudioModel"/> when constructed.
/// </summary>
public abstract class AudioParameter : IAudioParameter
{
    private readonly ParameterInfo _parameterInfo;
    private double _normalizedValue;

    /// <summary>
    /// <see cref="VpBridge.AudioUnit"/> containing this parameter.
    /// </summary>
    public AudioUnit AudioUnit { get; }

    /// <summary>
    /// <see cref="VpBridge.AudioModel"/> containing this parameter.
    /// </summary>
    public AudioModel AudioModel => AudioUnit.AudioModel;

    /// <inheritdoc />
    public uint ParameterId => _parameterInfo.Id;

    /// <inheritdoc />
    public ref readonly ParameterInfo ParameterInfo => ref _parameterInfo;

    double IAudioParameter.NormalizedValue
    {
        get => _normalizedValue;
        set => SetNormalizedValue(PlainToNormalized(NormalizedToPlain(value)));
    }


    /// <summary>
    /// Called when <see cref="IAudioParameter.NormalizedValue"/> or <see cref="PlainValue"/> is changed,
    /// before <see cref="ValueChanged"/> and <see cref="AudioUnit.ParameterValueChanged"/> occur.
    /// </summary>
    /// <param name="normalizedValue">Normalized value after the change.</param>
    protected virtual void OnNormalizedValueChanged(double normalizedValue) { }

    /// <summary>
    /// Plain value for display and standard usage.
    /// When this value is changed, <see cref="IComponentHandler.PerformEdit(uint, double)"/> is called.
    /// Call <see cref="BeginEdit"/> before changing this value from the user interface.
    /// </summary>
    public double PlainValue
    {
        get => NormalizedToPlain(((IAudioParameter)this).NormalizedValue);
        set
        {
            var newNormalized = PlainToNormalized(value);
            if (_normalizedValue != newNormalized)
            {
                SetNormalizedValue(newNormalized);
                AudioModel.PerformEdit(this, newNormalized);
            }
        }
    }

    private void SetNormalizedValue(double value)
    {
        if (_normalizedValue != value)
        {
            _normalizedValue = value;
            OnNormalizedValueChanged(value);
            ValueChanged?.Invoke(this, value);
            AudioUnit.OnParameterValueChanged(this, value);
        }
    }

    /// <summary>
    /// Occurs when <see cref="IAudioParameter.NormalizedValue"/> or <see cref="PlainValue"/> is changed.
    /// </summary>
    public event ParameterChangedEventHandler? ValueChanged;

    /// <summary>
    /// Initializes a new parameter and registers it to the root unit of <paramref name="audioUnit"/>.
    /// </summary>
    /// <param name="audioUnit">The unit that contains the parameter.</param>
    /// <param name="id">Parameter identifier.</param>
    /// <param name="title">Parameter title.</param>
    /// <param name="defaultPlainValue">Default plain value.</param>
    /// <param name="shortTitle">Short parameter title.</param>
    /// <param name="units">Unit label of the value (for example, "dB").</param>
    /// <param name="stepCount">Number of discrete steps. 0 for a continuous parameter.</param>
    /// <param name="flags">Parameter flags.</param>
    /// <exception cref="ArgumentNullException"><paramref name="audioUnit"/> is null.</exception>
    /// <exception cref="ArgumentException">A parameter with the same <paramref name="id"/> is already registered.</exception>
    protected AudioParameter(
        AudioUnit audioUnit,
        uint id,
        string title,
        double defaultPlainValue,
        string shortTitle = "",
        string units = "",
        int stepCount = 0,
        ParameterFlags flags = ParameterFlags.CanAutomate)
    {
        ArgumentNullException.ThrowIfNull(audioUnit);

        _parameterInfo = new ParameterInfo
        {
            Id = id,
            Title = title,
            ShortTitle = shortTitle,
            Units = units,
            StepCount = stepCount,
            DefaultNormalizedValue = PlainToNormalized(defaultPlainValue),
            UnitId = audioUnit.UnitId,
            Flags = flags,
        };

        AudioUnit = audioUnit;
        _normalizedValue = _parameterInfo.DefaultNormalizedValue;
        audioUnit.AddParameter(this);
    }

    /// <summary>
    /// Begins editing.
    /// <see cref="IComponentHandler.BeginEdit(uint)"/> is called.
    /// </summary>
    /// <returns>
    /// If the value change completes immediately, dispose this object after the value has been changed.
    /// Otherwise, call <see cref="EndEdit"/> later.
    /// </returns>
    public Editing BeginEdit()
    {
        AudioModel.BeginEdit(this);
        return new(this);
    }

    /// <summary>
    /// Ends editing.
    /// <see cref="IComponentHandler.EndEdit(uint)"/> is called.
    /// </summary>
    public void EndEdit()
    {
        AudioModel.EndEdit(this);
    }

    /// <inheritdoc />
    public virtual double NormalizedToPlain(double normalizedValue) => normalizedValue;

    /// <inheritdoc />
    /// <remarks>
    /// This method is called from the constructor of <see cref="AudioParameter"/> to compute the default normalized value,
    /// before the constructor body of a derived class runs.
    /// When overriding, do not depend on fields assigned in the constructor body of the derived class;
    /// initialize such fields with field initializers (including primary constructor parameters) instead.
    /// </remarks>
    public virtual double PlainToNormalized(double plainValue) => plainValue;

    /// <inheritdoc />
    public virtual string ToStringValue(double normalizedValue)
    {
        var plain = NormalizedToPlain(normalizedValue);
        return plain.ToString(CultureInfo.InvariantCulture);
    }

    /// <inheritdoc />
    public virtual bool TryParseValue(string value, out double normalizedValue)
    {
        if (double.TryParse(value, CultureInfo.InvariantCulture, out var plainValue))
        {
            normalizedValue = PlainToNormalized(plainValue);
            return true;
        }
        else
        {
            normalizedValue = 0;
            return false;
        }
    }

    /// <summary>
    /// When disposing, calls <see cref="EndEdit"/>.
    /// </summary>
    public readonly ref struct Editing(AudioParameter parameter)
    {
        /// <summary>
        /// Calls <see cref="EndEdit"/>.
        /// </summary>
        public readonly void Dispose()
        {
            parameter.EndEdit();
        }
    }
}

/// <summary>
/// Represents a continuous parameter whose plain value is linearly mapped from [<paramref name="minimum"/>, <paramref name="maximum"/>] to [0, 1].
/// </summary>
/// <param name="audioUnit">The unit that contains the parameter.</param>
/// <param name="id">Parameter identifier.</param>
/// <param name="title">Parameter title.</param>
/// <param name="defaultPlainValue">Default plain value.</param>
/// <param name="minimum">Minimum plain value.</param>
/// <param name="maximum">Maximum plain value.</param>
/// <param name="shortTitle">Short parameter title.</param>
/// <param name="units">Unit label of the value (for example, "dB").</param>
/// <param name="flags">Parameter flags.</param>
/// <exception cref="ArgumentException">The minimum and maximum values ​​are the same.</exception>
public class ContinuousAudioParameter(
    AudioUnit audioUnit,
    uint id,
    string title,
    double defaultPlainValue,
    double minimum,
    double maximum,
    string shortTitle = "",
    string units = "",
    byte digitCount = 4,
    ParameterFlags flags = ParameterFlags.CanAutomate)
    : AudioParameter(audioUnit, id, title, defaultPlainValue, shortTitle, units, 0, flags), IAudioParameter<double>
{
    private readonly double _range = EnforceRange(minimum, maximum);
    private readonly int _digitCount = digitCount;
    private readonly string _format = digitCount switch
    {
        0 => "F0",
        1 => "F1",
        2 => "F2",
        3 => "F3",
        4 => "F4",
        5 => "F5",
        6 => "F6",
        7 => "F7",
        8 => "F8",
        9 => "F9",
        var d => $"F{d}",
    };

    /// <summary>
    /// Minimum plain value.
    /// </summary>
    public double Minimum { get; } = minimum;

    /// <summary>
    /// Maximum plain value.
    /// </summary>
    public double Maximum { get; } = maximum;

    /// <inheritdoc />
    public double Value
    {
        get => PlainValue;
        set => PlainValue = value;
    }

    private static double EnforceRange(double minimum, double maximum)
    {
        return maximum == minimum
            ? throw new ArgumentException("The minimum and maximum values ​​are the same.", nameof(maximum))
            : maximum - minimum;
    }

    /// <inheritdoc />
    public override double NormalizedToPlain(double normalizedValue)
    {
        return Math.Round(normalizedValue * _range + Minimum, _digitCount);
    }

    /// <inheritdoc />
    public override double PlainToNormalized(double plainValue)
    {
        return Math.Clamp((Math.Round(plainValue, _digitCount) - Minimum) / _range, 0.0, 1.0);
    }

    /// <inheritdoc />
    public override string ToStringValue(double normalizedValue)
    {
        var plain = NormalizedToPlain(normalizedValue);
        return plain.ToString(_format, CultureInfo.InvariantCulture);
    }
}

/// <summary>
/// Represents a discrete parameter whose plain value is quantized into <see cref="StepCount"/> steps between <see cref="Minimum"/> and <see cref="Maximum"/>.
/// </summary>
/// <param name="audioUnit">The unit that contains the parameter.</param>
/// <param name="id">Parameter identifier.</param>
/// <param name="title">Parameter title.</param>
/// <param name="defaultPlainValue">Default plain value.</param>
/// <param name="minimum">Minimum plain value.</param>
/// <param name="maximum">Maximum plain value.</param>
/// <param name="stepCount">Number of discrete steps. Must be positive.</param>
/// <param name="shortTitle">Short parameter title.</param>
/// <param name="units">Unit label of the value (for example, "dB").</param>
/// <param name="flags">Parameter flags.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="stepCount"/> is zero or negative.</exception>
/// <exception cref="ArgumentException">The minimum and maximum values ​​are the same.</exception>
public class DiscreteAudioParameter(
    AudioUnit audioUnit,
    uint id,
    string title,
    double defaultPlainValue,
    double minimum,
    double maximum,
    int stepCount,
    string shortTitle = "",
    string units = "",
    byte digitCount = 4,
    ParameterFlags flags = ParameterFlags.CanAutomate)
    : AudioParameter(audioUnit, id, title, defaultPlainValue, shortTitle, units, stepCount, flags), IAudioParameter<double>
{
    private readonly double _coefficient = EnforceRange(minimum, maximum) / EnforcePositive(stepCount);
    private readonly string _format = digitCount switch
    {
        0 => "F0",
        1 => "F1",
        2 => "F2",
        3 => "F3",
        4 => "F4",
        5 => "F5",
        6 => "F6",
        7 => "F7",
        8 => "F8",
        9 => "F9",
        var d => $"F{d}",
    };

    /// <summary>
    /// Minimum plain value.
    /// </summary>
    public double Minimum { get; } = minimum;

    /// <summary>
    /// Maximum plain value.
    /// </summary>
    public double Maximum { get; } = maximum;

    /// <summary>
    /// Number of discrete steps.
    /// For example, 127 for min = 0, max = 127 and step = 1.
    /// </summary>
    public int StepCount { get; } = stepCount;

    /// <inheritdoc />
    public double Value
    {
        get => PlainValue;
        set => PlainValue = value;
    }

    private static double EnforceRange(double minimum, double maximum)
    {
        return maximum == minimum
            ? throw new ArgumentException("The minimum and maximum values ​​are the same.", nameof(maximum))
            : maximum - minimum;
    }

    private static int EnforcePositive(int stepCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stepCount);
        return stepCount;
    }

    /// <inheritdoc />
    public override double NormalizedToPlain(double normalizedValue)
    {
        return Math.Round(Math.Clamp(normalizedValue, 0.0, 1.0) * StepCount) * _coefficient + Minimum;
    }

    /// <inheritdoc />
    public override double PlainToNormalized(double plainValue)
    {
        return Math.Clamp(Math.Round((plainValue - Minimum) / _coefficient) / StepCount, 0.0, 1.0);
    }

    /// <inheritdoc />
    public override string ToStringValue(double normalizedValue)
    {
        var plain = NormalizedToPlain(normalizedValue);
        return plain.ToString(_format, CultureInfo.InvariantCulture);
    }
}

/// <summary>
/// Represents an on/off parameter. The normalized value is 0 for off and 1 for on.
/// </summary>
/// <param name="audioUnit">The unit that contains the parameter.</param>
/// <param name="id">Parameter identifier.</param>
/// <param name="title">Parameter title.</param>
/// <param name="defaultPlainValue">Default value.</param>
/// <param name="shortTitle">Short parameter title.</param>
/// <param name="units">Unit label of the value (for example, "dB").</param>
/// <param name="flags">Parameter flags.</param>
public class BoolAudioParameter(
    AudioUnit audioUnit,
    uint id,
    string title,
    bool defaultPlainValue,
    string shortTitle = "",
    string units = "",
    ParameterFlags flags = ParameterFlags.CanAutomate)
    : AudioParameter(audioUnit, id, title, defaultPlainValue ? 1.0 : 0.0, shortTitle, units, 1, flags), IAudioParameter<bool>
{
    /// <inheritdoc />
    public bool Value
    {
        get => PlainValue >= 0.5;
        set => PlainValue = value ? 1.0 : 0.0;
    }

    /// <inheritdoc />
    public override string ToStringValue(double normalizedValue)
    {
        return normalizedValue >= 0.5 ? "on" : "off";
    }

    /// <inheritdoc />
    public override bool TryParseValue(string value, out double normalizedValue)
    {
        switch (value.ToLower())
        {
            case "on":
                normalizedValue = 1.0;
                return true;

            case "off":
                normalizedValue = 0.0;
                return true;

            default:
                return base.TryParseValue(value, out normalizedValue);
        }
    }
}

/// <summary>
/// Represents a parameter that selects one string from a list. The plain value is the index of the selected string.
/// </summary>
/// <param name="audioUnit">The unit that contains the parameter.</param>
/// <param name="id">Parameter identifier.</param>
/// <param name="title">Parameter title.</param>
/// <param name="list">The choice list. Must contain two or more elements.</param>
/// <param name="defaultIndex">Index of the default choice.</param>
/// <param name="shortTitle">Short parameter title.</param>
/// <param name="units">Unit label of the value (for example, "dB").</param>
/// <param name="flags">Parameter flags.</param>
/// <exception cref="ArgumentException"><paramref name="list"/> contains fewer than two elements.</exception>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="defaultIndex"/> is out of range.</exception>
public class StringListAudioParameter(
    AudioUnit audioUnit,
    uint id,
    string title,
    string[] list,
    int defaultIndex,
    string shortTitle = "",
    string units = "",
    ParameterFlags flags = ParameterFlags.CanAutomate | ParameterFlags.IsList)
    : AudioParameter(audioUnit, id, title, defaultIndex, shortTitle, units, list.Length - 1, flags), IAudioParameter<string>
{
    private readonly string[] _list = Validate(list, defaultIndex);

    /// <summary>
    /// Gets the choice list.
    /// </summary>
    public ReadOnlySpan<string> List => _list;

    /// <inheritdoc />
    public string Value
    {
        get => _list[(int)PlainValue];
        set
        {
            for (var i = 0; i < _list.Length; i++)
            {
                if (value == _list[i])
                {
                    PlainValue = i;
                    return;
                }
            }

            throw new ArgumentException("The string is not included in the list.", nameof(value));
        }
    }

    private static string[] Validate(string[] list, int defaultIndex)
    {
        ArgumentNullException.ThrowIfNull(list);
        if (list.Length <= 1) throw new ArgumentException("The array must contain two or more elements.", nameof(list));
        if (list.Length <= (uint)defaultIndex) throw new ArgumentOutOfRangeException(nameof(defaultIndex));
        return list;
    }
    /// <inheritdoc />
    public override double NormalizedToPlain(double normalizedValue)
    {
        return Math.Round(Math.Clamp(normalizedValue, 0.0, 1.0) * (_list.Length - 1));
    }

    /// <inheritdoc />
    public override double PlainToNormalized(double plainValue)
    {
        return Math.Clamp(Math.Round(plainValue) / (_list.Length - 1), 0.0, 1.0);
    }

    /// <inheritdoc />
    public override string ToStringValue(double normalizedValue)
    {
        return _list[(int)NormalizedToPlain(normalizedValue)];
    }

    /// <inheritdoc />
    public override bool TryParseValue(string value, out double normalizedValue)
    {
        for (var i = 0; i < _list.Length; i++)
        {
            if (value == _list[i])
            {
                normalizedValue = PlainToNormalized(i);
                return true;
            }
        }

        normalizedValue = default;
        return false;
    }
}

/// <summary>
/// Represents a parameter that selects a program of <see cref="AudioProgramList"/> (a parameter with <see cref="ParameterFlags.IsProgramChange"/>).
/// The plain value is the index of the selected program.
/// When the value is changed, the selected program is applied to <see cref="AudioParameter.AudioUnit"/> by <see cref="AudioProgramList.ApplyProgram(int, VpBridge.AudioUnit)"/>,
/// except while <see cref="AudioUnit.LoadState(IBStream)"/> is in progress.
/// </summary>
/// <param name="audioUnit">The unit that contains the parameter. Its <see cref="UnitInfo.ProgramListId"/> must be the identifier of <paramref name="programList"/>.</param>
/// <param name="id">Parameter identifier.</param>
/// <param name="title">Parameter title.</param>
/// <param name="programList">The program list to select a program from. Must belong to the same model as <paramref name="audioUnit"/>.</param>
/// <param name="defaultProgramIndex">Index of the default program.</param>
/// <param name="shortTitle">Short parameter title.</param>
/// <param name="flags">Parameter flags. <see cref="ParameterFlags.IsProgramChange"/> is always added.</param>
/// <exception cref="ArgumentNullException"><paramref name="programList"/> is null.</exception>
/// <exception cref="ArgumentException">
/// <paramref name="programList"/> does not belong to the model of <paramref name="audioUnit"/>,
/// or <see cref="UnitInfo.ProgramListId"/> of <paramref name="audioUnit"/> is not the identifier of <paramref name="programList"/>.
/// </exception>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="defaultProgramIndex"/> is out of range.</exception>
public class ProgramChangeAudioParameter(
    AudioUnit audioUnit,
    uint id,
    string title,
    AudioProgramList programList,
    int defaultProgramIndex = 0,
    string shortTitle = "",
    ParameterFlags flags = ParameterFlags.CanAutomate | ParameterFlags.IsList)
    : AudioParameter(
        audioUnit,
        id,
        title,
        defaultProgramIndex,
        shortTitle,
        "",
        programList.Info.ProgramCount - 1,
        flags | ParameterFlags.IsProgramChange),
    IAudioParameter<int>
{
    /// <summary>
    /// Gets the program list to select a program from.
    /// </summary>
    public AudioProgramList ProgramList { get; } = Validate(audioUnit, programList, defaultProgramIndex);

    /// <summary>
    /// Index of the selected program.
    /// </summary>
    public int Value
    {
        get => (int)PlainValue;
        set => PlainValue = value;
    }

    private int LastIndex => ProgramList.Info.ProgramCount - 1;

    private static AudioProgramList Validate(AudioUnit audioUnit, AudioProgramList programList, int defaultProgramIndex)
    {
        ArgumentNullException.ThrowIfNull(audioUnit);
        ArgumentNullException.ThrowIfNull(programList);
        if (programList.AudioModel != audioUnit.AudioModel)
            throw new ArgumentException("The program list does not belong to the model of the unit.", nameof(programList));
        if (audioUnit.UnitInfo.ProgramListId != programList.ProgramListId)
            throw new ArgumentException("The program list id of the unit does not match the program list.", nameof(audioUnit));
        if ((uint)defaultProgramIndex >= (uint)programList.Info.ProgramCount)
            throw new ArgumentOutOfRangeException(nameof(defaultProgramIndex));
        return programList;
    }

    /// <inheritdoc />
    /// <remarks>Applies the selected program unless <see cref="AudioUnit.LoadState(IBStream)"/> is in progress.</remarks>
    protected override void OnNormalizedValueChanged(double normalizedValue)
    {
        if (AudioModel.IsLoadingState) return;

        ProgramList.ApplyProgram((int)NormalizedToPlain(normalizedValue), AudioUnit);
    }

    /// <inheritdoc />
    public override double NormalizedToPlain(double normalizedValue)
    {
        return LastIndex <= 0 ? 0.0 : Math.Round(Math.Clamp(normalizedValue, 0.0, 1.0) * LastIndex);
    }

    /// <inheritdoc />
    public override double PlainToNormalized(double plainValue)
    {
        return LastIndex <= 0 ? 0.0 : Math.Clamp(Math.Round(plainValue) / LastIndex, 0.0, 1.0);
    }

    /// <inheritdoc />
    public override string ToStringValue(double normalizedValue)
    {
        return ProgramList.TryGetProgramName((int)NormalizedToPlain(normalizedValue), out var name) ? name : "";
    }

    /// <inheritdoc />
    public override bool TryParseValue(string value, out double normalizedValue)
    {
        for (var i = 0; i <= LastIndex; i++)
        {
            if (ProgramList.TryGetProgramName(i, out var name) && value == name)
            {
                normalizedValue = PlainToNormalized(i);
                return true;
            }
        }

        normalizedValue = default;
        return false;
    }
}
