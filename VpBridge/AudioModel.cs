using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace VpBridge;

/// <summary>
/// Represents a root unit that holds all parameters and units of a plugin.
/// An instance is created for each of the edit controller and the audio processor.
/// </summary>
/// <param name="name">Unit name.</param>
/// <param name="programListId">Id of program list used in unit. (<see cref="UnitInfo.NoProgramListId"/> for no programs)</param>
public class AudioModel(string name, int programListId = UnitInfo.NoProgramListId)
    : AudioUnit(UnitInfo.RootUnitId, name, null, programListId), IContainer<int, IAudioUnit>, IContainer<int, IAudioProgramList>
{
    private readonly List<AudioUnit> _units = [];
    private readonly Dictionary<int, AudioUnit> _unitMap = [];
    private readonly List<AudioProgramList> _programLists = [];
    private readonly Dictionary<int, AudioProgramList> _programListMap = [];
    private EditControllerBase? _controller;

    /// <summary>
    /// Gets whether <see cref="AudioUnit.LoadState(IBStream)"/> of a unit in this model is in progress.
    /// </summary>
    internal protected bool IsLoadingState { get; set; }

    internal void SetController(EditControllerBase? controller)
    {
        _controller = controller;
    }

    internal void AddUnit(AudioUnit unit)
    {
        _unitMap.Add(unit.UnitId, unit);
        _units.Add(unit);
    }

    internal void AddProgramList(AudioProgramList programList)
    {
        _programListMap.Add(programList.ProgramListId, programList);
        _programLists.Add(programList);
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

    /// <summary>
    /// Notifies the host that editing of parameters begins. Has no effect if this has no edit controller.
    /// </summary>
    /// <returns>
    /// If the value change completes immediately, dispose this object after the value has been changed.
    /// Otherwise, call <see cref="EndGroupEdit"/> later.
    /// </returns>
    public GroupEditing BeginGroupEdit()
    {
        _controller?.BeginGroupEdit();
        return new(this);
    }

    /// <summary>
    /// Notifies the host that editing of parameters ends. Has no effect if this has no edit controller.
    /// </summary>
    public void EndGroupEdit()
    {
        _controller?.EndGroupEdit();
    }

    /// <summary>
    /// Requests the host to restart the component. Has no effect if this has no edit controller.
    /// </summary>
    /// <param name="flags">The reasons of the restart.</param>
    public void RestartComponent(RestartFlags flags)
    {
        _controller?.RestartComponent(flags);
    }

    /// <summary>
    /// Gets the unit with the specified identifier.
    /// </summary>
    /// <param name="id">The unit identifier.</param>
    /// <param name="unit">When this method returns <see langword="true"/>, contains the unit.</param>
    /// <returns><see langword="true"/> if the unit exists; otherwise, <see langword="false"/>.</returns>
    public bool TryGetUnitById(int id, [NotNullWhen(true)] out AudioUnit? unit)
    {
        return _unitMap.TryGetValue(id, out unit);
    }

    /// <summary>
    /// Gets the program list with the specified identifier.
    /// </summary>
    /// <param name="id">The program list identifier.</param>
    /// <param name="programList">When this method returns <see langword="true"/>, contains the program list.</param>
    /// <returns><see langword="true"/> if the program list exists; otherwise, <see langword="false"/>.</returns>
    public bool TryGetProgramListById(int id, [NotNullWhen(true)] out AudioProgramList? programList)
    {
        return _programListMap.TryGetValue(id, out programList);
    }

    /// <summary>
    /// Load the parameter changes into the model.
    /// </summary>
    /// <param name="processData">The process data passed from <see cref="AudioProcessorBase.Process(in ProcessData)"/>.</param>
    public void LoadState(in ProcessData processData)
    {
        IContainer<uint, IAudioParameter> container = this;

        using var aggregation = BeginAggregateEvent();
        foreach (var queue in processData.InputParameterChanges)
        {
            if (queue.GetPoint(queue.GetPointCount() - 1, out _, out var normalized) == HResult.Ok)
            {
                if (double.IsFinite(normalized) && container.TryGetById(queue.GetParameterId(), out var parameter))
                {
                    parameter.NormalizedValue = normalized;
                }
            }
        }
    }

    /// <inheritdoc />
    public override EventAggregation BeginAggregateEvent()
    {
        var result = base.BeginAggregateEvent();
        foreach (var unit in _units)
        {
            if (unit != this)
            {
                unit.BeginAggregateEvent();
            }
        }

        return result;
    }

    /// <inheritdoc />
    public override void EndAggregateEvent()
    {
        base.EndAggregateEvent();
        foreach (var unit in _units)
        {
            if (unit != this)
            {
                unit.EndAggregateEvent();
            }
        }
    }

    ReadOnlySpan<IAudioUnit> IContainer<int, IAudioUnit>.GetAll()
    {
        return CollectionsMarshal.AsSpan(_units);
    }

    bool IContainer<int, IAudioUnit>.TryGetById(int id, [NotNullWhen(true)] out IAudioUnit? value)
    {
        if (_unitMap.TryGetValue(id, out var unit))
        {
            value = unit;
            return true;
        }

        value = default;
        return false;
    }

    ReadOnlySpan<IAudioProgramList> IContainer<int, IAudioProgramList>.GetAll()
    {
        return CollectionsMarshal.AsSpan(_programLists);
    }

    bool IContainer<int, IAudioProgramList>.TryGetById(int id, [NotNullWhen(true)] out IAudioProgramList? value)
    {
        if (_programListMap.TryGetValue(id, out var programList))
        {
            value = programList;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>
    /// When disposing, calls <see cref="EndGroupEdit"/>.
    /// </summary>
    public readonly ref struct GroupEditing(AudioModel model)
    {
        /// <summary>
        /// Calls <see cref="EndGroupEdit"/>.
        /// </summary>
        public readonly void Dispose()
        {
            model.EndGroupEdit();
        }
    }
}
