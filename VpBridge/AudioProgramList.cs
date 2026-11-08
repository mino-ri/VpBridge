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
    ProgramListInfo Info { get; }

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
