namespace VpBridge;

public enum TransportControlAction : int
{
    Locate = 0,
    PlaybackStart,
    PlaybackStop,
    LocateAndPlaybackStart,
    PlaybackStopAndLocate,
    RecordOnPlaybackStart,
    LocateAndRecordOnPlaybackStart,
    RecordOff,
    RecordOffPlaybackStop,
    RecordOffPlaybackStopAndLocate,
    SetCycleStart,
    SetCycleEnd,
    CycleOn,
    CycleOff
}

[Flags]
public enum AutomationStates : int
{
    NoAutomation = 0,
    ReadState = 1 << 0,
    WriteState = 1 << 1,
    ReadWriteState = ReadState | WriteState
}

public enum BusDirection
{
    Input = 0,
    Output
}

[Flags]
public enum BusFlags : uint
{
    None = 0,
    DefaultActive = 1 << 0,
    IsControlVoltage = 1 << 1
}

public enum BusType
{
    Main = 0,
    Aux
}

public enum ChannelPluginLocation
{
    PreVolumeFader = 0,
    PostVolumeFader,
    UsedAsPanner
}

public enum Classification : uint
{
    CoreSoundSustainAndStrikes = 0,
    StaccatosAndShorts = 1,
    SameNoteTrillsRepeats = 2,
    IntervallicTrills = 3,
    AdditionalColors = 4,
    PitchAndDynamicGestures = 5,
    ScalesRunsAndArpeggios = 6,
    EffectsAndNoises = 7,
    Reserved1 = 8,
    Reserved2 = 9,
    CustomNoteOn1 = 10,
    CustomNoteOn2 = 11,
    CustomNoteOn3 = 12,
    CustomNoteOn4 = 13,
    CustomNoteOn5 = 14,
    CustomNoteOn6 = 15,
    Reserved3 = 16
}

[Flags]
public enum ComponentFlags : uint
{
    None = 0,
    Distributable = 1 << 0,
    SimpleModeSupported = 1 << 1
}

public enum ControllerNumber : short
{
    CtrlBankSelectMSB = 0,
    CtrlModWheel = 1,
    CtrlBreath = 2,
    CtrlFoot = 4,
    CtrlPortaTime = 5,
    CtrlDataEntryMSB = 6,
    CtrlVolume = 7,
    CtrlBalance = 8,
    CtrlPan = 10,
    CtrlExpression = 11,
    CtrlEffect1 = 12,
    CtrlEffect2 = 13,
    CtrlGPC1 = 16,
    CtrlGPC2 = 17,
    CtrlGPC3 = 18,
    CtrlGPC4 = 19,
    CtrlBankSelectLSB = 32,
    CtrlDataEntryLSB = 38,
    CtrlSustainOnOff = 64,
    CtrlPortaOnOff = 65,
    CtrlSustenutoOnOff = 66,
    CtrlSoftPedalOnOff = 67,
    CtrlLegatoFootSwOnOff = 68,
    CtrlHold2OnOff = 69,
    CtrlSoundVariation = 70,
    CtrlFilterCutoff = 71,
    CtrlReleaseTime = 72,
    CtrlAttackTime = 73,
    CtrlFilterResonance = 74,
    CtrlDecayTime = 75,
    CtrlVibratoRate = 76,
    CtrlVibratoDepth = 77,
    CtrlVibratoDelay = 78,
    CtrlSoundCtrler10 = 79,
    CtrlGPC5 = 80,
    CtrlGPC6 = 81,
    CtrlGPC7 = 82,
    CtrlGPC8 = 83,
    CtrlPortaControl = 84,
    CtrlEff1Depth = 91,
    CtrlEff2Depth = 92,
    CtrlEff3Depth = 93,
    CtrlEff4Depth = 94,
    CtrlEff5Depth = 95,
    CtrlDataIncrement = 96,
    CtrlDataDecrement = 97,
    CtrlNRPNSelectLSB = 98,
    CtrlNRPNSelectMSB = 99,
    CtrlRPNSelectLSB = 100,
    CtrlRPNSelectMSB = 101,
    CtrlAllSoundsOff = 120,
    CtrlResetAllCtrlers = 121,
    CtrlLocalCtrlOnOff = 122,
    CtrlAllNotesOff = 123,
    CtrlOmniModeOff = 124,
    CtrlOmniModeOn = 125,
    CtrlPolyModeOnOff = 126,
    CtrlPolyModeOn = 127,
    AfterTouch = 128,
    PitchBend = 129,
    CountCtrlNumber,
    CtrlProgramChange = 130,
    CtrlPolyPressure = 131,
    CtrlQuarterFrame = 132,
    SystemSongSelect = 133,
    SystemSongPointer = 134,
    SystemCableSelect = 135,
    SystemTuneRequest = 136,
    SystemMidiClockStart = 137,
    SystemMidiClockContinue = 138,
    SystemMidiClockStop = 139,
    SystemActiveSensing = 140
}

public enum DataType : uint
{
    MidiSysEx = 0
}

public enum PrefetchableSupport : uint
{
    IsNeverPrefetchable = 0,
    IsYetPrefetchable,
    IsNotYetPrefetchable,
    NumPrefetchableSupport
}

[Flags]
public enum EventFlags : ushort
{
    None = 0,
    IsLive = 1 << 0,
    UserReserved1 = 1 << 14,
    UserReserved2 = 1 << 15
}

public enum EventType : ushort
{
    NoteOnEvent = 0,
    NoteOffEvent = 1,
    DataEvent = 2,
    PolyPressureEvent = 3,
    NoteExpressionValueEvent = 4,
    NoteExpressionTextEvent = 5,
    ChordEvent = 6,
    ScaleEvent = 7,
    NoteExpressionIntValueEvent = 8,
    LegacyMIDICCOutEvent = 65535
}

[Flags]
public enum ProcessContextRequirementFlags : uint
{
    None = 0,
    SystemTime = 1 <<  0,
    ContinousTimeSamples = 1 <<  1,
    ProjectTimeMusic = 1 <<  2,
    BarPositionMusic = 1 <<  3,
    CycleMusic = 1 <<  4,
    SamplesToNextClock = 1 <<  5,
    Tempo = 1 <<  6,
    TimeSignature = 1 <<  7,
    Chord = 1 <<  8,
    FrameRate = 1 <<  9,
    TransportState = 1 << 10
}

[Flags]
public enum FrameRateFlags : uint
{
    None = 0,
    PullDownRate = 1 << 0,
    DropRate = 1 << 1
}

public enum IoMode
{
    Simple = 0,
    Advanced,
    OfflineProcessing
}

public enum KeyswitchTypeId : uint
{
    NoteOn = 0,
    OnTheFly,
    OnRelease,
    KeyRangeTypeId
}

public enum KnobMode : int
{
    CircularMode = 0,
    RelativCircularMode,
    LinearMode
}

public enum ChordMasks : ushort
{
    ChordMask = 0x0FFF,
    ReservedMask = 0xF000
}

public enum MediaType
{
    Audio = 0,
    Event,
    NumMediaTypes
}

[Flags]
public enum NoteExpressionTypeFlags
{
    None = 0,
    IsBipolar = 1 << 0,
    IsOneShot = 1 << 1,
    IsAbsolute = 1 << 2,
    AssociatedParameterIdValid = 1 << 3
}

public enum NoteExpressionTypeId : uint
{
    VolumeTypeId = 0,
    PanTypeId,
    TuningTypeId,
    VibratoTypeId,
    ExpressionTypeId,
    BrightnessTypeId,
    TextTypeId,
    PhonemeTypeId,
    CustomStart = 100000,
    CustomEnd = 200000,
    Midi2AssignablePerNoteControllerStart = 201000,
    Midi2AssignablePerNoteControllerEnd = 201255,
    Midi2RegisteredPerNoteControllerStart = 202000,
    Midi2RegisteredPerNoteControllerPlayingPosition = Midi2RegisteredPerNoteControllerStart + 0x0C,
    Midi2RegisteredPerNoteControllerEnd = 202255,
    Midi2NoteOnAttributeStart = 203000,
    Midi2NoteOnOrchestralArticulationStart = Midi2NoteOnAttributeStart + 0x10,
    Midi2NoteOnOrchestralArticulationEnd = Midi2NoteOnAttributeStart + 0x1F,
    Midi2NoteOnAttributeEnd = 203255,
    Midi2NoteOffAttributeStart = 204000,
    Midi2NoteOffOrchestralArticulation = Midi2NoteOffAttributeStart + 0x10,
    Midi2NoteOffAttributeEnd = 204255,
    InvalidTypeId = 0xFFFFFFFF
}

public enum NoteIdUserRange
{
    LowerBound = -10000,
    UpperBound = -1000
}

[Flags]
public enum ParameterFlags : int
{
    None = 0,
    CanAutomate = 1 << 0,
    IsReadOnly = 1 << 1,
    IsWrapAround = 1 << 2,
    IsList = 1 << 3,
    IsHidden = 1 << 4,
    IsProgramChange = 1 << 15,
    IsBypass = 1 << 16
}

public enum PhysicalUITypeId : uint
{
    XMovement = 0,
    YMovement,
    Pressure,
    TypeCount,
    Invalid = 0xFFFFFFFF
}

public enum ProcessMode : int
{
    Realtime,
    Prefetch,
    Offline
}

public enum ProgressType : uint
{
    AsyncStateRestoration = 0,
    UIBackgroundTask
}

[Flags]
public enum RestartFlags : int
{
    None = 0,
    ReloadComponent = 1 << 0,
    IoChanged = 1 << 1,
    ParamValuesChanged = 1 << 2,
    LatencyChanged = 1 << 3,
    ParamTitlesChanged = 1 << 4,
    MidiCCAssignmentChanged = 1 << 5,
    NoteExpressionChanged = 1 << 6,
    IoTitlesChanged = 1 << 7,
    PrefetchableSupportChanged = 1 << 8,
    RoutingInfoChanged = 1 << 9,
    KeyswitchChanged = 1 << 10,
    ParamIDMappingChanged = 1 << 11
}

[Flags]
public enum ProcessContextStates : uint
{
    None = 0,
    Playing = 1 << 1,
    CycleActive = 1 << 2,
    Recording = 1 << 3,
    SystemTimeValid = 1 << 8,
    ContTimeValid = 1 << 17,
    ProjectTimeMusicValid = 1 << 9,
    BarPositionValid = 1 << 11,
    CycleValid = 1 << 12,
    TempoValid = 1 << 10,
    TimeSigValid = 1 << 13,
    ChordValid = 1 << 18,
    SmpteValid = 1 << 14,
    ClockValid = 1 << 15
}

public enum SymbolicSampleSize
{
    Sample32,
    Sample64
}

public enum TransportPositionType : int
{
    Samples,
    QuarterNotes
}
