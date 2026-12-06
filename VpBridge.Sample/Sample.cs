using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using VpBridge.Metadata;

namespace VpBridge.Sample;

public static partial class SampleFactory
{
    [UnmanagedCallersOnly(EntryPoint = "GetPluginFactory")]
    public static nint GetPluginFactory()
    {
        try
        {
            SampleLogger.WriteAccess([]);
            var factory = new AudioPluginFactory(new PFactoryInfo
            {
                Vendor = "Minori",
                Email = "hojo.origami@gmail.com",
                Url = "https://github.com/mino-ri/VpBridge",
            });
            factory.Register<SampleProcessor>();
            factory.Register<SampleController>();
            var pointer = factory.ExportToNative();

            SampleLogger.WriteLog($"[return] {pointer}");
            return pointer;
        }
        catch (Exception ex)
        {
            SampleLogger.WriteException(ex);
            return 0;
        }
    }
}

[VstModel("Sample", typeof(ISampleModel))]
public partial class SampleModel;

public interface ISampleModel
{
    [VstParameter(1, 0.5, 0.0, 1.0)]
    double Volume { get; }
}

public class SampleController : ModelEditController<SampleModel>, IPluginClassInfoProvider
{
    public static PluginClassInfo ClassInfo { get; } = new()
    {
        ClassId = new Guid("372b6881-ed5e-42f4-9bba-24ea2da96fdf"),
        Category = PluginCategory.Controller,
        Name = "Sample Controller",
        Vendor = "Minori",
    };
}

public class SampleProcessor : ModelProcessor<SampleModel>, IPluginClassInfoProvider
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

    public override void OnActivate(bool isActive)
    {
        SampleLogger.WriteAccess([isActive]);
    }

    protected override void OnSetup(in ProcessSetup processSetup)
    {
        SampleLogger.WriteAccess([processSetup.ProcessMode, processSetup.SymbolicSampleSize, processSetup.SampleRate, processSetup.MaxSamplesPerBlock]);
    }

    protected override BusContainer CreateBusContainer() => new(
        eventInputBuses: [new EventBus("Event In", 16)],
        audioOutputBuses: [new AudioBus("Main")]);

    protected override void Process(in ProcessData data)
    {
        try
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
        catch (Exception ex)
        {
            SampleLogger.WriteException(ex);
        }
    }

    public override bool CanProcessSampleSize(SymbolicSampleSize symbolicSampleSize)
    {
        var result = base.CanProcessSampleSize(symbolicSampleSize);
        SampleLogger.WriteAccess([symbolicSampleSize, result]);
        return result;
    }

    public override bool TryGetRoutingInfo(in RoutingInfo inInfo, out RoutingInfo outInfo)
    {
        var result = base.TryGetRoutingInfo(inInfo, out outInfo);
        SampleLogger.WriteAccess([result, inInfo.MediaType, inInfo.BusIndex, inInfo.Channel, outInfo.MediaType, outInfo.BusIndex, outInfo.Channel]);
        return result;
    }

    public override uint LatencySamples
    {
        get
        {
            var result = base.LatencySamples;
            SampleLogger.WriteAccess([result]);
            return result;
        }
    }

    public override uint TailSamples
    {
        get
        {
            var result = (uint)ProcessSetup.SampleRate;
            SampleLogger.WriteAccess([result]);
            return result;
        }
    }
}
