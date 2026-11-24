using System.Runtime.InteropServices;

namespace VpBridge.Sample;

public static partial class SampleFactory
{
    private static nint Factory;

    [UnmanagedCallersOnly(EntryPoint = "GetPluginFactory")]
    public static nint GetPluginFactory()
    {
        try
        {
            SampleLogger.WriteAccess([]);
            if (Factory == 0)
            {
                var factory = new AudioPluginFactory(new PFactoryInfo
                {
                    Vendor = "Minori",
                    Email = "hojo.origami@gmail.com",
                    Url = "https://github.com/mino-ri/VpBridge",
                });
                factory.Register<SampleProcessor>();
                factory.Register<SampleController>();
                Factory = ((IPluginFactory)factory).Retain().ExportToNative();
            }

            SampleLogger.WriteLog($"[return] {Factory}");
            return Factory;
        }
        catch (Exception ex)
        {
            SampleLogger.WriteException(ex);
            return 0;
        }
    }
}

public class SampleModel : AudioModel
{
    public ContinuousAudioParameter VolumeParameter { get; }

    public SampleModel() : base("Sample")
    {
        VolumeParameter = new(this, 1, "volume", 0.5, 0.0, 1.0, "vol");
    }
}

public class SampleController : ModelEditController<SampleModel>, IPluginClassInfoProvider<SampleController>
{
    public static PluginClassInfo ClassInfo { get; } = new()
    {
        ClassId = new Guid("372b6881-ed5e-42f4-9bba-24ea2da96fdf"),
        Category = PluginCategory.Controller,
        Name = "Sample Controller",
        Vendor = "Minori",
    };
}

public class SampleProcessor : ModelProcessor<SampleModel>, IPluginClassInfoProvider<SampleProcessor>
{
    private bool _isNoteOn;
    private double _phase = 0.0;

    public static PluginClassInfo ClassInfo { get; } = new()
    {
        ClassId = new Guid("8446e06b-4df9-4b69-81d7-80fdcda7e7a2"),
        Category = PluginCategory.Processor,
        SubCategories = PluginSubCategory.Instrument,
        Name = "Sample",
        Vendor = "Minori",
    };

    public override Guid ControllerClassId => SampleController.ClassInfo.ClassId;

    public override void OnActivate(bool isActive) { }

    protected override void OnSetup(in ProcessSetup processSetup) { }

    protected override BusContainer CreateBusContainer() => new(
        eventInputBuses: [new EventBus("Event In", 16)],
        audioOutputBuses: [new AudioBus("Main")]);

    protected override void Process(in ProcessData data)
    {
        if (!IsProcessing) return;

        Model.LoadState(in data);

        foreach (var @event in data.InputEvents)
        {
            switch (@event.Type)
            {
                case EventType.NoteOnEvent:
                    _isNoteOn = true;
                    break;

                case EventType.NoteOffEvent:
                    _isNoteOn = false;
                    _phase = 0.0;
                    break;
            }
        }

        var left = data.GetOutputAudioBufferAsFloat32(0, 0);
        var right = data.GetOutputAudioBufferAsFloat32(0, 1);
        if (_isNoteOn)
        {
            for (var i = 0; i < left.Length; i++)
            {
                _phase += 0.0078125;
                _phase -= (int)_phase;

                var value = (float)(Math.Sin(_phase * 2 * Math.PI) * Model.VolumeParameter.Value);
                left[i] = value;
                right[i] = value;
            }
        }
        else
        {
            left.Clear();
            right.Clear();
        }
    }
}
