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
    public unsafe NativeRefArray<AudioBusBuffers> Inputs
    {
        readonly get => new(_inputs, (uint)_numInputs);
        set
        {
            _inputs = value._first;
            _numInputs = (int)value._count;
        }
    }

    public unsafe NativeRefArray<AudioBusBuffers> Outputs
    {
        readonly get => new(_outputs, (uint)_numOutputs);
        set
        {
            _outputs = value._first;
            _numOutputs = (int)value._count;
        }
    }

    public readonly Span<float> GetInputAudioBufferAsFloat32(int busIndex, int channel)
    {
        if (SymbolicSampleSize != SymbolicSampleSize.Sample32)
            throw new InvalidOperationException("SymbolicSampleSize must be Sample32.");
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)busIndex, (uint)_numInputs, nameof(busIndex));
        ref var bus = ref Inputs[busIndex];
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, (uint)bus.NumChannels, nameof(channel));
        return bus.GetBuffer<float>(channel, SampleCount);
    }

    public readonly Span<double> GetInputAudioBufferAsFloat64(int busIndex, int channel)
    {
        if (SymbolicSampleSize != SymbolicSampleSize.Sample64)
            throw new InvalidOperationException("SymbolicSampleSize must be Sample64.");
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)busIndex, (uint)_numInputs, nameof(busIndex));
        ref var bus = ref Inputs[busIndex];
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, (uint)bus.NumChannels, nameof(channel));
        return bus.GetBuffer<double>(channel, SampleCount);
    }

    public readonly Span<float> GetOutputAudioBufferAsFloat32(int busIndex, int channel)
    {
        if (SymbolicSampleSize != SymbolicSampleSize.Sample32)
            throw new InvalidOperationException("SymbolicSampleSize must be Sample32.");
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)busIndex, (uint)_numInputs, nameof(busIndex));
        ref var bus = ref Outputs[busIndex];
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, (uint)bus.NumChannels, nameof(channel));
        return bus.GetBuffer<float>(channel, SampleCount);
    }

    public readonly Span<double> GetOutputAudioBufferAsFloat64(int busIndex, int channel)
    {
        if (SymbolicSampleSize != SymbolicSampleSize.Sample64)
            throw new InvalidOperationException("SymbolicSampleSize must be Sample64.");
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)busIndex, (uint)_numInputs, nameof(busIndex));
        ref var bus = ref Outputs[busIndex];
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, (uint)bus.NumChannels, nameof(channel));
        return bus.GetBuffer<double>(channel, SampleCount);
    }
}

partial struct ParameterChanges
{
    public Enumerator GetEnumerator() => new(this);

    public ref struct Enumerator(ParameterChanges parent)
    {
        private readonly ParameterChanges _parent = parent;
        private readonly int _count = parent.GetParameterCount();
        private int _index = -1;

        public readonly ParamValueQueue Current => _parent.GetParameterData(_index);

        public bool MoveNext()
        {
            if (_index >= _count) return false;
            _index++;
            return true;
        }

        public void Reset()
        {
            _index = -1;
        }
    }
}

partial struct ParamValueQueue
{
    public Enumerator GetEnumerator() => new(this);

    public ref struct Enumerator(ParamValueQueue parent)
    {
        private readonly ParamValueQueue _parent = parent;
        private readonly int _count = parent.GetPointCount();
        private int _index = -1;

        public readonly (int sampleOffset, double value) Current
        {
            get
            {
                _parent.GetPoint(_index, out var sampleOffset, out var value).ThrowIfFailed();
                return (sampleOffset, value);
            }
        }

        public bool MoveNext()
        {
            if (_index >= _count) return false;
            _index++;
            return true;
        }

        public void Reset()
        {
            _index = -1;
        }
    }
}

partial struct EventList
{
    public Enumerator GetEnumerator() => new(this);

    public ref struct Enumerator(EventList parent)
    {
        private readonly EventList _parent = parent;
        private readonly int _count = parent.GetEventCount();
        private int _index = -1;

        public readonly Event Current
        {
            get
            {
                _parent.GetEvent(_index, out var @event).ThrowIfFailed();
                return @event;
            }
        }

        public bool MoveNext()
        {
            if (_index >= _count) return false;
            _index++;
            return true;
        }

        public void Reset()
        {
            _index = -1;
        }
    }
}

partial struct ChordEvent
{
    public unsafe readonly string? GetText() => Text == null ? null : new string(Text, 0, TextLen);
}

partial struct NoteExpressionTextEvent
{
    public unsafe readonly string? GetText() => Text == null ? null : new string(Text, 0, checked((int)TextLen));
}

partial struct ScaleEvent
{
    public unsafe readonly string? GetText() => Text == null ? null : new string(Text, 0, TextLen);
}

partial struct UnitInfo
{
    /// <summary>
    /// Identifier for the top level unit (root)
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
