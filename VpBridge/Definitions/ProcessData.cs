using System.Collections;

namespace VpBridge;

partial struct AudioBusBuffers
{
    internal unsafe Span<T> GetBuffer<T>(int channel, int sampleCount)
        where T : unmanaged
    {
        return new Span<T>(_channelBuffers[channel], sampleCount);
    }
}

partial struct ProcessData
{
    /// <summary>
    /// Gets or sets the buffers of the audio input buses.
    /// </summary>
    public unsafe NativeRefArray<AudioBusBuffers> Inputs
    {
        readonly get => new(_inputs, (uint)_numInputs);
        set
        {
            _inputs = value._first;
            _numInputs = (int)value._count;
        }
    }

    /// <summary>
    /// Gets or sets the buffers of the audio output buses.
    /// </summary>
    public unsafe NativeRefArray<AudioBusBuffers> Outputs
    {
        readonly get => new(_outputs, (uint)_numOutputs);
        set
        {
            _outputs = value._first;
            _numOutputs = (int)value._count;
        }
    }

    /// <summary>
    /// Gets the 32-bit floating-point sample buffer of the specified input bus and channel.
    /// </summary>
    /// <param name="busIndex">The index of the input bus.</param>
    /// <param name="channel">The index of the channel in the bus.</param>
    /// <returns>A span of <see cref="SampleCount"/> samples.</returns>
    /// <exception cref="InvalidOperationException"><see cref="SymbolicSampleSize"/> is not <see cref="SymbolicSampleSize.Sample32"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="busIndex"/> or <paramref name="channel"/> is out of range.</exception>
    public readonly Span<float> GetInputAudioBufferAsFloat32(int busIndex, int channel)
    {
        if (SymbolicSampleSize != SymbolicSampleSize.Sample32)
            throw new InvalidOperationException("SymbolicSampleSize must be Sample32.");
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)busIndex, (uint)_numInputs, nameof(busIndex));
        ref var bus = ref Inputs[busIndex];
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, (uint)bus.NumChannels, nameof(channel));
        return bus.GetBuffer<float>(channel, SampleCount);
    }

    /// <summary>
    /// Gets the 64-bit floating-point sample buffer of the specified input bus and channel.
    /// </summary>
    /// <param name="busIndex">The index of the input bus.</param>
    /// <param name="channel">The index of the channel in the bus.</param>
    /// <returns>A span of <see cref="SampleCount"/> samples.</returns>
    /// <exception cref="InvalidOperationException"><see cref="SymbolicSampleSize"/> is not <see cref="SymbolicSampleSize.Sample64"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="busIndex"/> or <paramref name="channel"/> is out of range.</exception>
    public readonly Span<double> GetInputAudioBufferAsFloat64(int busIndex, int channel)
    {
        if (SymbolicSampleSize != SymbolicSampleSize.Sample64)
            throw new InvalidOperationException("SymbolicSampleSize must be Sample64.");
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)busIndex, (uint)_numInputs, nameof(busIndex));
        ref var bus = ref Inputs[busIndex];
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, (uint)bus.NumChannels, nameof(channel));
        return bus.GetBuffer<double>(channel, SampleCount);
    }

    /// <summary>
    /// Gets the 32-bit floating-point sample buffer of the specified output bus and channel.
    /// </summary>
    /// <param name="busIndex">The index of the output bus.</param>
    /// <param name="channel">The index of the channel in the bus.</param>
    /// <returns>A span of <see cref="SampleCount"/> samples.</returns>
    /// <exception cref="InvalidOperationException"><see cref="SymbolicSampleSize"/> is not <see cref="SymbolicSampleSize.Sample32"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="busIndex"/> or <paramref name="channel"/> is out of range.</exception>
    public readonly Span<float> GetOutputAudioBufferAsFloat32(int busIndex, int channel)
    {
        if (SymbolicSampleSize != SymbolicSampleSize.Sample32)
            throw new InvalidOperationException("SymbolicSampleSize must be Sample32.");
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)busIndex, (uint)_numOutputs, nameof(busIndex));
        ref var bus = ref Outputs[busIndex];
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, (uint)bus.NumChannels, nameof(channel));
        return bus.GetBuffer<float>(channel, SampleCount);
    }

    /// <summary>
    /// Gets the 64-bit floating-point sample buffer of the specified output bus and channel.
    /// </summary>
    /// <param name="busIndex">The index of the output bus.</param>
    /// <param name="channel">The index of the channel in the bus.</param>
    /// <returns>A span of <see cref="SampleCount"/> samples.</returns>
    /// <exception cref="InvalidOperationException"><see cref="SymbolicSampleSize"/> is not <see cref="SymbolicSampleSize.Sample64"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="busIndex"/> or <paramref name="channel"/> is out of range.</exception>
    public readonly Span<double> GetOutputAudioBufferAsFloat64(int busIndex, int channel)
    {
        if (SymbolicSampleSize != SymbolicSampleSize.Sample64)
            throw new InvalidOperationException("SymbolicSampleSize must be Sample64.");
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)busIndex, (uint)_numOutputs, nameof(busIndex));
        ref var bus = ref Outputs[busIndex];
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, (uint)bus.NumChannels, nameof(channel));
        return bus.GetBuffer<double>(channel, SampleCount);
    }
}

partial struct ParameterChanges
{
    /// <summary>
    /// Gets the number of elements in the collection.
    /// </summary>
    public int Count => IsNull ? 0 : GetParameterCount();

    /// <summary>
    /// Returns an enumerator that iterates through the parameter value queues.
    /// </summary>
    /// <returns>An enumerator for the parameter value queues.</returns>
    public Enumerator GetEnumerator() => new(this);

    /// <summary>
    /// Enumerates the parameter value queues of <see cref="ParameterChanges"/>.
    /// </summary>
    /// <param name="parent">The parameter changes to enumerate.</param>
    public ref struct Enumerator(ParameterChanges parent)
    {
        private readonly ParameterChanges _parent = parent;
        private readonly int _count = parent.Count;
        private int _index = -1;

        /// <summary>
        /// Gets the parameter value queue at the current position of the enumerator.
        /// </summary>
        public readonly ParamValueQueue Current => _parent.GetParameterData(_index);

        /// <summary>
        /// Advances the enumerator to the next parameter value queue.
        /// </summary>
        /// <returns><see langword="true"/> if the enumerator was successfully advanced; <see langword="false"/> if the enumerator has passed the end.</returns>
        public bool MoveNext()
        {
            if (_index + 1 >= _count) return false;
            _index++;
            return true;
        }

        /// <summary>
        /// Sets the enumerator to its initial position, which is before the first element.
        /// </summary>
        public void Reset()
        {
            _index = -1;
        }
    }
}

partial struct ParamValueQueue
{
    /// <summary>
    /// Gets the number of elements in the collection.
    /// </summary>
    public int Count => IsNull ? 0 : GetPointCount();
    
    /// <summary>
    /// Returns an enumerator that iterates through the points of this queue.
    /// </summary>
    /// <returns>An enumerator for the points.</returns>
    public Enumerator GetEnumerator() => new(this);

    /// <summary>
    /// Enumerates the points of <see cref="ParamValueQueue"/>.
    /// </summary>
    /// <param name="parent">The queue to enumerate.</param>
    public ref struct Enumerator(ParamValueQueue parent)
    {
        private readonly ParamValueQueue _parent = parent;
        private readonly int _count = parent.Count;
        private int _index = -1;

        /// <summary>
        /// Gets the point at the current position of the enumerator,
        /// as a pair of the sample offset in the current block and the normalized value.
        /// </summary>
        /// <exception cref="Exception">Getting the point failed. See <see cref="HResult.ThrowIfFailed"/> for the exception types.</exception>
        public readonly (int sampleOffset, double value) Current
        {
            get
            {
                _parent.GetPoint(_index, out var sampleOffset, out var value).ThrowIfFailed();
                return (sampleOffset, value);
            }
        }

        /// <summary>
        /// Advances the enumerator to the next point.
        /// </summary>
        /// <returns><see langword="true"/> if the enumerator was successfully advanced; <see langword="false"/> if the enumerator has passed the end.</returns>
        public bool MoveNext()
        {
            if (_index + 1 >= _count) return false;
            _index++;
            return true;
        }

        /// <summary>
        /// Sets the enumerator to its initial position, which is before the first element.
        /// </summary>
        public void Reset()
        {
            _index = -1;
        }
    }
}

partial struct EventList
{
    /// <summary>
    /// Gets the number of elements in the collection.
    /// </summary>
    public int Count => IsNull ? 0 : GetEventCount();

    /// <summary>
    /// Returns an enumerator that iterates through the events of this list.
    /// </summary>
    /// <returns>An enumerator for the events.</returns>
    public Enumerator GetEnumerator() => new(this);

    /// <summary>
    /// Enumerates the events of <see cref="EventList"/>.
    /// </summary>
    /// <param name="parent">The event list to enumerate.</param>
    public ref struct Enumerator(EventList parent)
    {
        private readonly EventList _parent = parent;
        private readonly int _count = parent.Count;
        private int _index = -1;

        /// <summary>
        /// Gets the event at the current position of the enumerator.
        /// </summary>
        /// <exception cref="Exception">Getting the event failed. See <see cref="HResult.ThrowIfFailed"/> for the exception types.</exception>
        public readonly Event Current
        {
            get
            {
                _parent.GetEvent(_index, out var @event).ThrowIfFailed();
                return @event;
            }
        }

        /// <summary>
        /// Advances the enumerator to the next event.
        /// </summary>
        /// <returns><see langword="true"/> if the enumerator was successfully advanced; <see langword="false"/> if the enumerator has passed the end.</returns>
        public bool MoveNext()
        {
            if (_index + 1 >= _count) return false;
            _index++;
            return true;
        }

        /// <summary>
        /// Sets the enumerator to its initial position, which is before the first element.
        /// </summary>
        public void Reset()
        {
            _index = -1;
        }
    }
}

partial struct ChordEvent
{
    /// <summary>
    /// Gets the chord name text.
    /// </summary>
    /// <returns>The text, or <see langword="null"/> if no text is set.</returns>
    public unsafe readonly string? GetText() => Text == null ? null : new string(Text, 0, TextLen);
}

partial struct NoteExpressionTextEvent
{
    /// <summary>
    /// Gets the note expression text.
    /// </summary>
    /// <returns>The text, or <see langword="null"/> if no text is set.</returns>
    public unsafe readonly string? GetText() => Text == null ? null : new string(Text, 0, checked((int)TextLen));
}

partial struct ScaleEvent
{
    /// <summary>
    /// Gets the scale name text.
    /// </summary>
    /// <returns>The text, or <see langword="null"/> if no text is set.</returns>
    public unsafe readonly string? GetText() => Text == null ? null : new string(Text, 0, TextLen);
}

partial struct UnitInfo
{
    /// <summary>
    /// Identifier for the top level unit (root).
    /// </summary>
    public const int RootUnitId = 0;

    /// <summary>
    /// Used for the root unit which does not have a parent.
    /// </summary>
    public const int NoParentUnitId = -1;

    /// <summary>
    /// No programs are used in the unit.
    /// </summary>
    public const int NoProgramListId = -1;
}
