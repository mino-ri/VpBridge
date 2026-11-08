namespace VpBridge;

/// <summary>
/// Provides a base implementation of an edit controller whose parameters and units are defined by <typeparamref name="TModel"/>.
/// </summary>
/// <typeparam name="TModel">The model type that defines the parameters and units.</typeparam>
public abstract class ModelEditController<TModel> : EditControllerBase
    where TModel : AudioModel, IAudioModelProvider<TModel>
{
    /// <summary>
    /// Gets the model of this controller, created by <see cref="IAudioModelProvider{TModel}.CreateForController(EditControllerBase)"/>.
    /// </summary>
    public TModel Model { get; }
    /// <inheritdoc />
    protected override IContainer<uint, IAudioParameter> Parameters => Model;
    /// <inheritdoc />
    protected override IContainer<int, IAudioUnit> Units => Model;
    /// <inheritdoc />
    protected override IContainer<int, IAudioProgramList> ProgramLists => Model;

    /// <summary>
    /// Initializes a new instance and creates <see cref="Model"/>.
    /// </summary>
    protected ModelEditController()
    {
        Model = TModel.CreateForController(this);
    }

    /// <inheritdoc />
    /// <remarks>Loads the parameter values into <see cref="Model"/> by <see cref="AudioModel.LoadState(IBStream)"/>.</remarks>
    protected override void SetComponentState(IBStream state)
    {
        Model.LoadState(state);
    }
}

/// <summary>
/// Provides factory methods of a model for <see cref="ModelEditController{TModel}"/> and <see cref="ModelAudioProcessor{TModel}"/>.
/// </summary>
/// <typeparam name="TModel">The model type.</typeparam>
public interface IAudioModelProvider<out TModel>
{
    /// <summary>
    /// Creates a model for an edit controller.
    /// </summary>
    /// <param name="controller">The edit controller that owns the model. It is not fully constructed when this method is called.</param>
    /// <returns>A new model.</returns>
    static abstract TModel CreateForController(EditControllerBase controller);
    /// <summary>
    /// Creates a model for an audio processor.
    /// </summary>
    /// <returns>A new model.</returns>
    static abstract TModel CreateForProcessor();
}