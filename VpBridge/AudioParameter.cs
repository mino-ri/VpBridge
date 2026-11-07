namespace VpBridge;

public interface IAudioParameter
{
    uint ParameterId { get; }

    ParameterInfo ParameterInfo { get; }

    double PlainValue { get; set; }

    double NormalizedValue { get; set; }

    double NormalizedToPlain(double normalizedValue);

    double PlainToNormalized(double plainValue);

    bool TryParseValue(string value, out double normalizedValue);

    string ToStringValue(double normalizedValue);
}

// TODO: デフォルト実装を提供
public class AudioParameter
{
}
