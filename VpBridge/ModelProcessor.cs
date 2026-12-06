namespace VpBridge;

/// <summary>
/// Provides a base implementation of an audio processor whose parameters are defined by <typeparamref name="TModel"/>.
/// </summary>
/// <typeparam name="TModel">The model type that defines the parameters and units.</typeparam>
public abstract class ModelProcessor<TModel> : AudioProcessorBase
    where TModel : AudioModel, new()
{
    /// <inheritdoc />
    public override IBusContainer BusContainer => field ??= CreateBusContainer();

    /// <summary>
    /// Gets the model of this processor, created by the parameterless constructor of <typeparamref name="TModel"/>.
    /// </summary>
    public TModel Model { get; } = new TModel();

    /// <summary>
    /// Creates the bus definitions of this component. Called only once.
    /// </summary>
    /// <returns>The bus definitions.</returns>
    protected abstract BusContainer CreateBusContainer();

    /// <inheritdoc />
    /// <remarks>Loads the parameter values into <see cref="Model"/> by <see cref="AudioUnit.LoadState(IBStream)"/>.</remarks>
    public override void SetState(IBStream state)
    {
        Model.LoadState(state);
    }

    /// <inheritdoc />
    /// <remarks>Saves the parameter values of <see cref="Model"/> by <see cref="AudioUnit.SaveState(IBStream)"/>.</remarks>
    public override void GetState(IBStream state)
    {
        Model.SaveState(state);
    }

    /// <inheritdoc />
    public override bool IsProgramDataSupported(int listId)
    {
        return Model.TryGetProgramListById(listId, out _);
    }

    /// <inheritdoc />
    public override bool TryGetProgramData(int listId, int programIndex, IBStream data)
    {
        return Model.TryGetProgramListById(listId, out var programList) && programList.TryGetProgramData(programIndex, data);
    }

    /// <inheritdoc />
    public override bool TrySetProgramData(int listId, int programIndex, IBStream data)
    {
        return Model.TryGetProgramListById(listId, out var programList) && programList.TrySetProgramData(programIndex, data);
    }
}
