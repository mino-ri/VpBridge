namespace VpBridge;

public abstract class ModelEditController<TModel> : EditControllerBase
    where TModel : AudioModel, IAudioModelProvider<TModel>
{
    public TModel Model { get; }
    protected override IContainer<uint, IAudioParameter> Parameters => Model;
    protected override IContainer<int, IAudioUnit> Units => Model;
    protected override IContainer<int, IAudioProgramList> ProgramLists => Model;

    protected ModelEditController()
    {
        Model = TModel.CreateForController(this);
    }
}

public interface IAudioModelProvider<out TModel>
{
    static abstract TModel CreateForController(EditControllerBase controller);
    static abstract TModel CreateForProcessor();
}