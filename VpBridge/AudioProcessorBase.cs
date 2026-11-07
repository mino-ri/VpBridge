namespace VpBridge;

public abstract class AudioProcessorBase : AudioComponentBase, IAudioProcessor, IProcessContextRequirements
{
    private ProcessSetup _processSetup;

    public ref readonly ProcessSetup ProcessSetup => ref _processSetup;
    public virtual uint LatencySamples => 0;
    public virtual uint TailSamples => 0;
    public virtual ProcessContextRequirementFlags ProcessContextRequirements => ProcessContextRequirementFlags.None;

    protected abstract void OnSetupProcessing(in ProcessSetup processSetup);
    protected abstract void Process(in ProcessData data);

    public bool IsProcessing { get; private set; }

    public virtual bool CanProcessSampleSize(SymbolicSampleSize symbolicSampleSize)
    {
        return symbolicSampleSize == SymbolicSampleSize.Sample32;
    }

    public virtual bool TrySetSetBusArrangements(ReadOnlySpan<SpeakerArrangement> inputs, ReadOnlySpan<SpeakerArrangement> outputs)
    {
        var inputBuses = BusContainer.GetAllAudioInputBuses();
        var outputBuses = BusContainer.GetAllAudioOutputBuses();
        if (inputBuses.Length != inputs.Length || outputBuses.Length != outputs.Length)
        {
            return false;
        }

        for (int i = 0; i < inputs.Length; i++)
        {
            if (inputBuses[i].SpeakerArrangement.GetChannelCount() != inputs[i].GetChannelCount())
            {
                return false;
            }
        }

        for (int i = 0; i < outputs.Length; i++)
        {
            if (outputBuses[i].SpeakerArrangement.GetChannelCount() != outputs[i].GetChannelCount())
            {
                return false;
            }
        }

        for (int i = 0; i < inputs.Length; i++)
        {
            inputBuses[i].SpeakerArrangement = inputs[i];
        }

        for (int i = 0; i < outputs.Length; i++)
        {
            outputBuses[i].SpeakerArrangement = outputs[i];
        }

        return true;
    }

    HResult IAudioProcessor.Process(in ProcessData data)
    {
        Process(in data);
        return HResult.Ok;
    }

    HResult IAudioProcessor.GetBusArrangement(BusDirection dir, int index, ref SpeakerArrangement arr)
    {
        arr = BusContainer.GetAudioBus(dir, index).SpeakerArrangement;
        return HResult.Ok;
    }

    HResult IAudioProcessor.SetBusArrangements(ReadOnlySpan<SpeakerArrangement> inputs, ReadOnlySpan<SpeakerArrangement> outputs)
    {
        return HResult.FromBool(TrySetSetBusArrangements(inputs, outputs));
    }

    HResult IAudioProcessor.CanProcessSampleSize(SymbolicSampleSize symbolicSampleSize)
    {
        return HResult.FromBool(CanProcessSampleSize(symbolicSampleSize));
    }

    HResult IAudioProcessor.SetupProcessing(in ProcessSetup setup)
    {
        if (CanProcessSampleSize(setup.SymbolicSampleSize))
        {
            _processSetup = setup;
            OnSetupProcessing(in setup);
            return HResult.True;
        }

        return HResult.False;
    }

    HResult IAudioProcessor.SetProcessing(bool state)
    {
        IsProcessing = state;
        return HResult.Ok;
    }

    uint IAudioProcessor.GetLatencySamples() => LatencySamples;

    uint IAudioProcessor.GetTailSamples() => TailSamples;

    ProcessContextRequirementFlags IProcessContextRequirements.GetProcessContextRequirements() => ProcessContextRequirements;
}
