namespace VpBridge;

public abstract class ModelAudioProcessor<TModel> : AudioProcessorBase
    where TModel : AudioModel, IAudioModelProvider<TModel>
{
    public TModel Model { get; } = TModel.CreateForProcessor();

    // TODO: 実装
    public override Guid ControllerClassId { get; }

    // TODO: 実装
    public override IBusContainer BusContainer { get; }
}
