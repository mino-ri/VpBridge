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
public class AudioUnit : IAudioUnit
{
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
}
