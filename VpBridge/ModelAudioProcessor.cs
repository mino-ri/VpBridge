namespace VpBridge;

/// <summary>
/// Provides a base implementation of an audio processor whose parameters are defined by <typeparamref name="TModel"/>.
/// </summary>
/// <typeparam name="TModel">The model type that defines the parameters and units.</typeparam>
public abstract class ModelAudioProcessor<TModel> : AudioProcessorBase
    where TModel : AudioModel, IAudioModelProvider<TModel>
{
    /// <inheritdoc />
    public override IBusContainer BusContainer => field ??= CreateBusContainer();

    /// <summary>
    /// Gets the model of this processor, created by <see cref="IAudioModelProvider{TModel}.CreateForProcessor"/>.
    /// </summary>
    public TModel Model { get; } = TModel.CreateForProcessor();

    /// <summary>
    /// Creates the bus definitions of this component. Called only once.
    /// </summary>
    /// <returns></returns>
    protected abstract BusContainer CreateBusContainer();

    /// <inheritdoc />
    /// <remarks>Loads the parameter values into <see cref="Model"/> by <see cref="AudioModel.LoadState(IBStream)"/>.</remarks>
    public override void SetState(IBStream state)
    {
        Model.LoadState(state);
    }

    /// <inheritdoc />
    /// <remarks>Saves the parameter values of <see cref="Model"/> by <see cref="AudioModel.SaveState(IBStream)"/>.</remarks>
    public override void GetState(IBStream state)
    {
        Model.SaveState(state);
    }
}
