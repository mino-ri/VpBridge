using System.Runtime.InteropServices;
using VpBridge.Interop;
using VpBridge.SourceGen;

namespace VpBridge;

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1AudioBusBuffers.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe partial struct AudioBusBuffers
{

    public int NumChannels;

    public ulong SilenceFlags;

    private void** _channelBuffers;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1BusInfo.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct BusInfo
{

    public MediaType MediaType;

    public BusDirection Direction;

    public int ChannelCount;

    [GeneratedConverter(typeof(string))]
    private String128 _name;

    public BusType BusType;

    public BusFlags Flags;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1Chord.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct Chord
{

    public byte KeyNote;

    public byte RootNote;

    public ChordMasks ChordMask;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1ChordEvent.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe partial struct ChordEvent
{

    public short Root;

    public short BassNote;

    public short Mask;

    public ushort TextLen;

    public char* Text;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1DataEvent.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe partial struct DataEvent
{

    private uint _size;

    public DataType Type;

    [NativeArray(nameof(_size))]
    private byte* _bytes;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1DataExchangeBlock.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe partial struct DataExchangeBlock
{

    [NativeArray(nameof(_size))]
    private byte* _data;

    private uint _size;

    public uint BlockId;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1Event.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct Event
{

    public int BusIndex;

    public int SampleOffset;

    public double PpqPosition;

    public EventFlags Flags;

    public EventType Type;

    public EventContent Content;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1FrameRate.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct FrameRate
{

    public uint FramesPerSecond;

    public FrameRateFlags Flags;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1IContextMenuItem.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct ContextMenuItem
{

    [GeneratedConverter(typeof(string))]
    private String128 _name;

    public int Tag;

    public ContextMenuItemFlags Flags;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1KeyswitchInfo.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct KeyswitchInfo
{

    public KeyswitchTypeId TypeId;

    [GeneratedConverter(typeof(string))]
    private String128 _title;

    [GeneratedConverter(typeof(string))]
    private String128 _shortTitle;

    public int KeyswitchMin;

    public int KeyswitchMax;

    public int KeyRemapped;

    public int UnitId;

    public int Flags;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1LegacyMIDICCOutEvent.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct LegacyMidiCCOutEvent
{

    public byte ControlNumber;

    public sbyte Channel;

    public sbyte Value;

    public sbyte Value2;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1Midi1ControllerParamIDAssignment.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct Midi1ControllerParamIdAssignment
{

    public uint PId;

    public int BusIndex;

    public byte Channel;

    public ControllerNumber Controller;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1Midi2Controller.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct Midi2Controller
{

    public byte Byte1;

    public byte Byte2;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1Midi2ControllerParamIDAssignment.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct Midi2ControllerParamIdAssignment
{

    public uint PId;

    public int BusIndex;

    public byte Channel;

    public Midi2Controller Controller;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1NoteExpressionIntValueEvent.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct NoteExpressionIntValueEvent
{

    public NoteExpressionTypeId TypeId;

    public int NoteId;

    public ulong Value;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1NoteExpressionTextEvent.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe partial struct NoteExpressionTextEvent
{

    public NoteExpressionTypeId TypeId;

    public int NoteId;

    public uint TextLen;

    public char* Text;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1NoteExpressionTypeInfo.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct NoteExpressionTypeInfo
{

    public NoteExpressionTypeId TypeId;

    [GeneratedConverter(typeof(string))]
    private String128 _title;

    [GeneratedConverter(typeof(string))]
    private String128 _shortTitle;

    [GeneratedConverter(typeof(string))]
    private String128 _units;

    public int UnitId;

    public NoteExpressionValueDescription ValueDesc;

    public uint AssociatedParameterId;

    public NoteExpressionTypeFlags Flags;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1NoteExpressionValueDescription.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct NoteExpressionValueDescription
{

    public double DefaultValue;

    public double Minimum;

    public double Maximum;

    public int StepCount;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1NoteExpressionValueEvent.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct NoteExpressionValueEvent
{

    public NoteExpressionTypeId TypeId;

    public int NoteId;

    public double Value;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1NoteOffEvent.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct NoteOffEvent
{

    public short Channel;

    public short Pitch;

    public float Velocity;

    public int NoteId;

    public float Tuning;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1NoteOn.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Explicit)]
public partial struct EventContent
{

    [FieldOffset(0)]
    public NoteOnEvent NoteOn;

    [FieldOffset(0)]
    public NoteOffEvent NoteOff;

    [FieldOffset(0)]
    public DataEvent Data;

    [FieldOffset(0)]
    public PolyPressureEvent PolyPressure;

    [FieldOffset(0)]
    public NoteExpressionValueEvent NoteExpressionValue;

    [FieldOffset(0)]
    public NoteExpressionTextEvent NoteExpressionText;

    [FieldOffset(0)]
    public NoteExpressionIntValueEvent NoteExpressionIntValue;

    [FieldOffset(0)]
    public ChordEvent Chord;

    [FieldOffset(0)]
    public ScaleEvent Scale;

    [FieldOffset(0)]
    public LegacyMidiCCOutEvent MidiCCOut;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1NoteOnEvent.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct NoteOnEvent
{

    public short Channel;

    public short Pitch;

    public float Tuning;

    public float Velocity;

    public int Length;

    public int NoteId;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1ParameterInfo.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct ParameterInfo
{

    public uint Id;

    [GeneratedConverter(typeof(string))]
    private String128 _title;

    [GeneratedConverter(typeof(string))]
    private String128 _shortTitle;

    [GeneratedConverter(typeof(string))]
    private String128 _units;

    public int StepCount;

    public double DefaultNormalizedValue;

    public int UnitId;

    public ParameterFlags Flags;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1PhysicalUIMap.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct PhysicalUIMap
{

    public PhysicalUITypeId PhysicalUITypeId;

    public NoteExpressionTypeId NoteExpressionTypeId;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1PolyPressureEvent.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct PolyPressureEvent
{

    public short Channel;

    public short Pitch;

    public float Pressure;

    public int NoteId;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1ProcessContext.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct ProcessContext
{

    public ProcessContextStates State;

    public double SampleRate;

    public long ProjectTimeSamples;

    public long SystemTime;

    public long ContinousTimeSamples;

    public double ProjectTimeMusic;

    public double BarPositionMusic;

    public double CycleStartMusic;

    public double CycleEndMusic;

    public double Tempo;

    public int TimeSigNumerator;

    public int TimeSigDenominator;

    public Chord Chord;

    public int SmpteOffsetSubframes;

    public FrameRate FrameRate;

    public int SamplesToNextClock;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1ProcessData.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe ref partial struct ProcessData
{

    public ProcessMode ProcessMode;

    public SymbolicSampleSize SymbolicSampleSize;

    public int SampleCount;

    private int _numInputs;

    private int _numOutputs;

    [NativeArray(nameof(_numInputs))]
    private AudioBusBuffers* _inputs;

    [NativeArray(nameof(_numOutputs))]
    private AudioBusBuffers* _outputs;

    public ParameterChanges InputParameterChanges;

    public ParameterChanges OutputParameterChanges;

    public EventList InputEvents;

    public EventList OutputEvents;

    public NullableRef<ProcessContext> ProcessContext;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1ProcessSetup.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct ProcessSetup
{

    public ProcessMode ProcessMode;

    public SymbolicSampleSize SymbolicSampleSize;

    public int MaxSamplesPerBlock;

    public double SampleRate;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1ProgramListInfo.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct ProgramListInfo
{

    public int Id;

    [GeneratedConverter(typeof(string))]
    private String128 _name;

    public int ProgramCount;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1RepresentationInfo.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct RepresentationInfo
{

    [GeneratedConverter(typeof(string))]
    private Byte64 _vender;

    [GeneratedConverter(typeof(string))]
    private Byte64 _name;

    [GeneratedConverter(typeof(string))]
    private Byte64 _version;

    [GeneratedConverter(typeof(string))]
    private Byte64 _host;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1RoutingInfo.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct RoutingInfo
{

    public MediaType MediaType;

    public int BusIndex;

    public int Channel;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1Samples.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Explicit)]
public partial struct Samples
{

    [FieldOffset(0)]
    public long SampleCount;

    [FieldOffset(0)]
    public double QuarterNotes;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1ScaleEvent.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public unsafe partial struct ScaleEvent
{

    public short Root;

    public short Mask;

    public ushort TextLen;

    public char* Text;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1TransportPosition.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct TransportPosition
{

    public TransportPositionType Type;

    public Samples Samples;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1UnitInfo.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public partial struct UnitInfo
{

    public int Id;

    public int ParentUnitId;

    [GeneratedConverter(typeof(string))]
    private String128 _name;

    public int ProgramListId;
}
