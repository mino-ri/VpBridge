namespace VpBridge;

public interface IAudioUnit
{
    int UnitId { get; }

    UnitInfo UnitInfo { get; }
}

// TODO: デフォルト実装を提供
public class AudioUnit
{
}
