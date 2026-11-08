using System.Globalization;

namespace VpBridge;

/// <summary>
/// Represents a audio parameter for <see cref="EditControllerBase"/>.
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
/// <param name="normalizedValue">Value after the change.</param>
public delegate void ParameterChangedEventHandler(AudioParameter sender, double normalizedValue);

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
        set
        {
            if (_normalizedValue != value)
            {
                _normalizedValue = value;
                ValueChanged?.Invoke(this, value);
            }
        }
    }

    /// <summary>
    /// Plain value for display and standard usage.
    /// When this value is changed, <see cref="IComponentHandler.PerformEdit(uint, double)"/> is called.
    /// </summary>
    public double PlainValue
    {
        get => NormalizedToPlain(((IAudioParameter)this).NormalizedValue);
        set
        {
            var newNormalized = PlainToNormalized(value);
            if (_normalizedValue != newNormalized)
            {
                ((IAudioParameter)this).NormalizedValue = newNormalized;
                AudioModel.PreferEdit(this, newNormalized);
            }
        }
    }

    /// <summary>
    /// Called when an <see cref="IAudioParameter.NormalizedValue"/> or <see cref="PlainValue"/> is changed.
    /// </summary>
    public event ParameterChangedEventHandler? ValueChanged;

    protected AudioParameter(
        AudioUnit audioUnit,
        uint id,
        string title,
        double defaultPlainValue,
        string shortTitle = "",
        string units = "",
        int stepCount = 0,
        ParameterFlags flags = ParameterFlags.CanAutomate | ParameterFlags.IsWrapAround)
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
        audioUnit.AudioModel.AddParameter(this);
    }

    /// <summary>
    /// Begin editting.
    /// <see cref="IComponentHandler.BeginEdit(uint)"/> is called.
    /// </summary>
    /// <returns>
    /// If the value change completes immediately, dispose this object after the value has been changed.
    /// Otherwise, call <see cref="EndEdit"/> later.
    /// </returns>
    public AudioParameterEditting BeginEdit()
    {
        AudioModel.BeginEdit(this);
        return new(this);
    }

    /// <summary>
    /// End editting.
    /// <see cref="IComponentHandler.EndEdit(uint)"/> is called.
    /// </summary>
    public void EndEdit()
    {
        AudioModel.EndEdit(this);
    }

    /// <inheritdoc />
    public virtual double NormalizedToPlain(double normalizedValue) => normalizedValue;

    /// <inheritdoc />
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
}

/// <summary>
/// When disposing, calls <see cref="AudioParameter.EndEdit"/>.
/// </summary>
public readonly ref struct AudioParameterEditting(AudioParameter parameter)
{
    /// <summary>
    /// Calls <see cref="AudioParameter.EndEdit"/>.
    /// </summary>
    public readonly void Dispose()
    {
        parameter.EndEdit();
    }
}

public abstract class ContinuousAudioParameter(
    AudioUnit audioUnit,
    uint id,
    string title,
    double defaultPlainValue,
    double minimum,
    double maximum,
    string shortTitle = "",
    string units = "",
    ParameterFlags flags = ParameterFlags.CanAutomate | ParameterFlags.IsWrapAround)
    : AudioParameter(audioUnit, id, title, defaultPlainValue, shortTitle, units, 0, flags), IAudioParameter<double>
{
    private readonly double _range = maximum - minimum;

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

    /// <inheritdoc />
    public override double NormalizedToPlain(double normalizedValue)
    {
        return normalizedValue * _range + Minimum;
    }

    /// <inheritdoc />
    public override double PlainToNormalized(double plainValue)
    {
        return (plainValue - Minimum) / _range;
    }
}

public abstract class DiscreteAudioParameter : AudioParameter, IAudioParameter<double>
{
    private readonly double _coefficient;

    /// <summary>
    /// Minimum plain value.
    /// </summary>
    public double Minimum { get; }

    /// <summary>
    /// Maximum plain value.
    /// </summary>
    public double Maximum { get; }

    /// <summary>
    /// Number of discrete steps.
    /// For example, 127 for min = 0, max = 127 and step = 1.
    /// </summary>
    public int StepCount { get; }

    public DiscreteAudioParameter(
        AudioUnit audioUnit,
        uint id,
        string title,
        double defaultPlainValue,
        double minimum,
        double maximum,
        int stepCount,
        string shortTitle = "",
        string units = "",
        ParameterFlags flags = ParameterFlags.CanAutomate | ParameterFlags.IsWrapAround)
        : base(audioUnit, id, title, defaultPlainValue, shortTitle, units, stepCount, flags)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stepCount);
        _coefficient = (maximum - minimum) / StepCount;
        StepCount = stepCount;
        Minimum = minimum;
        Maximum = maximum;
    }

    /// <inheritdoc />
    public double Value
    {
        get => PlainValue;
        set => PlainValue = value;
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
}

public abstract class BoolAudioParameter(
    AudioUnit audioUnit,
    uint id,
    string title,
    bool defaultPlainValue,
    string shortTitle = "",
    string units = "",
    ParameterFlags flags = ParameterFlags.CanAutomate | ParameterFlags.IsWrapAround)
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

public abstract class StringListAudioParameter : AudioParameter, IAudioParameter<string>
{
    private readonly string[] _list;

    /// <summary>
    /// Gets the choice list.
    /// </summary>
    public ReadOnlySpan<string> List => _list;

    public StringListAudioParameter(
        AudioUnit audioUnit,
        uint id,
        string title,
        string[] list,
        int defaultIndex,
        string shortTitle = "",
        string units = "",
        ParameterFlags flags = ParameterFlags.CanAutomate | ParameterFlags.IsWrapAround | ParameterFlags.IsList)
        : base(audioUnit, id, title, defaultIndex, shortTitle, units, list.Length - 1, flags)
    {
        if (list.Length <= 1) throw new ArgumentException("The array must contain two or more elements.", nameof(list));
        if (list.Length <= (uint)defaultIndex) throw new ArgumentOutOfRangeException(nameof(defaultIndex));

        _list = list;
    }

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
