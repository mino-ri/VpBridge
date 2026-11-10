namespace VpBridge;

/// <summary>
/// Provides a base implementation of an edit controller whose parameters and units are defined by <typeparamref name="TModel"/>.
/// </summary>
/// <typeparam name="TModel">The model type that defines the parameters and units.</typeparam>
public abstract class ModelEditController<TModel> : EditControllerBase
    where TModel : AudioModel, new()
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
        Model = new TModel();
        Model.SetController(this);
    }

    /// <inheritdoc />
    /// <remarks>Loads the parameter values into <see cref="Model"/> by <see cref="AudioModel.LoadState(IBStream)"/>.</remarks>
    protected override void SetComponentState(IBStream state)
    {
        Model.LoadState(state);
    }

    /// <inheritdoc />
    protected override bool TrySetUnitProgramData(int listOrUnitId, int programIndex, IBStream data)
    {
        // programIndex が未指定な場合、 Unit 自体の状態を設定する
        if (programIndex < 0)
        {
            if (!Model.TryGetUnitById(listOrUnitId, out var unit))
            {
                return false;
            }

            unit.LoadState(data);
            return true;
        }

        // programIndex が指定されている場合、プログラムリストのプログラムを設定する
        return Model.TryGetProgramListById(listOrUnitId, out var programList) &&
            programList.TrySetProgramData(programIndex, data);
    }
}
