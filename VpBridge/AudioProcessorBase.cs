namespace VpBridge;

/// <summary>
/// Provides a base implementation of <see cref="IAudioProcessor"/> and <see cref="IProcessContextRequirements"/>.
/// </summary>
public abstract class AudioProcessorBase : AudioComponentBase, IAudioProcessor, IProcessContextRequirements, IAudioPresentationLatency, IProgramListData
{
    private ProcessSetup _processSetup;

    /// <summary>
    /// Gets the processing setup most recently accepted in <see cref="IAudioProcessor.SetupProcessing(in VpBridge.ProcessSetup)"/>.
    /// </summary>
    public ref readonly ProcessSetup ProcessSetup => ref _processSetup;

    /// <summary>
    /// Gets the processing latency in samples. The default implementation returns 0.
    /// </summary>
    public virtual uint LatencySamples => 0;

    /// <summary>
    /// Gets the tail length in samples. The default implementation returns 0.
    /// </summary>
    public virtual uint TailSamples => 0;

    /// <summary>
    /// Gets the process context information required by this processor. The default implementation returns <see cref="ProcessContextRequirementFlags.None"/>.
    /// </summary>
    public virtual ProcessContextRequirementFlags ProcessContextRequirements => ProcessContextRequirementFlags.None;

    /// <summary>
    /// Called when the host sets up processing with a setup accepted by <see cref="CanProcessSampleSize(SymbolicSampleSize)"/>.
    /// </summary>
    /// <param name="processSetup">The processing setup.</param>
    protected abstract void OnSetup(in ProcessSetup processSetup);

    /// <summary>
    /// Processes an audio block.
    /// </summary>
    /// <param name="data">The data of the block to process.</param>
    protected abstract void Process(in ProcessData data);

    /// <summary>
    /// Gets whether processing is currently enabled by the host.
    /// </summary>
    public bool IsProcessing { get; private set; }

    /// <summary>
    /// Determines whether the specified sample size is supported.
    /// </summary>
    /// <param name="symbolicSampleSize">The sample size to check.</param>
    /// <returns><see langword="true"/> if supported; otherwise, <see langword="false"/>. The default implementation supports only <see cref="SymbolicSampleSize.Sample32"/>.</returns>
    public virtual bool CanProcessSampleSize(SymbolicSampleSize symbolicSampleSize)
    {
        return symbolicSampleSize == SymbolicSampleSize.Sample32;
    }

    /// <summary>
    /// Tries to apply the speaker arrangements requested by the host to the audio buses.
    /// </summary>
    /// <param name="inputs">The requested arrangements of the audio input buses.</param>
    /// <param name="outputs">The requested arrangements of the audio output buses.</param>
    /// <returns>
    /// <see langword="true"/> if the arrangements were applied; otherwise, <see langword="false"/>.
    /// The default implementation accepts only when the number of buses and the channel count of each bus match the current ones.
    /// </returns>
    public virtual bool TrySetBusArrangements(ReadOnlySpan<SpeakerArrangement> inputs, ReadOnlySpan<SpeakerArrangement> outputs)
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

    /// <summary>
    /// 
    /// </summary>
    /// <param name="listId">The program list identifier.</param>
    /// <returns><see langword="true"/> if the program list exists; otherwise, <see langword="false"/>.</returns>
    public virtual bool IsProgramDataSupported(int listId) => false;

    /// <summary>
    /// Called when the host gets the state of the program data.
    /// </summary>
    /// <param name="listId">The program list identifier.</param>
    /// <param name="programIndex">The index of the program.</param>
    /// <param name="data">The stream to write to.</param>
    /// <returns><see langword="true"/> if the program list exists; otherwise, <see langword="false"/>.</returns>
    public virtual bool TryGetProgramData(int listId, int programIndex, IBStream data) => false;

    /// <summary>
    /// Called when the host replaces the state of the program data.
    /// </summary>
    /// <param name="listId">The program list identifier.</param>
    /// <param name="programIndex">The index of the program.</param>
    /// <param name="data">The stream to read from.</param>
    /// <returns><see langword="true"/> if the program list exists; otherwise, <see langword="false"/>.</returns>
    public virtual bool TrySetProgramData(int listId, int programIndex, IBStream data) => false;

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
        return HResult.FromBool(TrySetBusArrangements(inputs, outputs));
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
            OnSetup(in setup);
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

    HResult IAudioPresentationLatency.SetAudioPresentationLatencySamples(BusDirection dir, int busIndex, uint latencyInSamples)
    {
        BusContainer.GetAudioBus(dir, busIndex).SpeakerLatencySamples = latencyInSamples;
        return HResult.Ok;
    }

    HResult IProgramListData.ProgramDataSupported(int listId)
    {
        return HResult.FromBool(IsProgramDataSupported(listId));
    }

    HResult IProgramListData.GetProgramData(int listId, int programIndex, IBStream data)
    {
        return HResult.FromBool(TryGetProgramData(listId, programIndex, data));
    }

    HResult IProgramListData.SetProgramData(int listId, int programIndex, IBStream data)
    {
        return HResult.FromBool(TrySetProgramData(listId, programIndex, data));
    }
}
