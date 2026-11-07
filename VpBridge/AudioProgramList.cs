namespace VpBridge;

public interface IAudioProgramList
{
    int ProgramListId { get; }

    ProgramListInfo Info { get; }

    bool TryGetProgramName(int programIndex, out string name);

    bool HasProgramPitchNames(int programIndex);

    bool TryGetProgramPitchName(int programIndex, short midiPitch, out string pitchName);

    bool TryGetProgramInfo(int programIndex, string attributeId, out string attributeValue);
}

// TODO: デフォルト実装を提供
public class AudioProgramList
{
}
