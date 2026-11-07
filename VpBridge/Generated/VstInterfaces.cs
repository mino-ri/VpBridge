using System.Runtime.InteropServices;
using VpBridge.Interop;
using VpBridge.SourceGen;

namespace VpBridge;

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IAttributeList.html">GitHub Doc</a>
/// </summary>
partial struct AttributeList;

[Guid("1E5F0AEB-CC7F-4533-A254-401138AD5EE4")]
[GeneratedFCom(true)]
public partial interface IAttributeList : IUnknown
{

    HResult SetInt([MarshalBy(typeof(Utf8Marshaller))] string id, long value);

    HResult GetInt([MarshalBy(typeof(Utf8Marshaller))] string id, out long value);

    HResult SetFloat([MarshalBy(typeof(Utf8Marshaller))] string id, double value);

    HResult GetFloat([MarshalBy(typeof(Utf8Marshaller))] string id, out double value);

    HResult SetString([MarshalBy(typeof(Utf8Marshaller))] string id, string text);

    HResult GetString([MarshalBy(typeof(Utf8Marshaller))] string id, [MarshalBy(typeof(SpanSizeMarshaller<char>), CountName = "sizeInBytes")] Span<char> text);

    HResult SetBinary([MarshalBy(typeof(Utf8Marshaller))] string id, [MarshalBy(typeof(ReadOnlySpanSizeMarshaller<byte>), CountName = "sizeInBytes")] ReadOnlySpan<byte> data);

    HResult GetBinary([MarshalBy(typeof(Utf8Marshaller))] string id, [MarshalBy(typeof(SpanSizeMarshaller<byte>), CountName = "sizeInBytes")] out Span<byte> data);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IAudioPresentationLatency.html">GitHub Doc</a>
/// </summary>
[Guid("309ECE78-EB7D-4FAE-8B22-25D909FD08B6")]
[GeneratedFCom]
public partial interface IAudioPresentationLatency : IUnknown
{

    HResult SetAudioPresentationLatencySamples(BusDirection dir, int busIndex, uint latencyInSamples);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IAudioProcessor.html">GitHub Doc</a>
/// </summary>
[Guid("42043F99-B7DA-453C-A569-E79D9AAEC33D")]
[GeneratedFCom]
public partial interface IAudioProcessor : IUnknown
{

    HResult SetBusArrangements([MarshalBy(typeof(ReadOnlySpanCountMarshaller<SpeakerArrangement>), CountName = "numIns")] ReadOnlySpan<SpeakerArrangement> inputs, [MarshalBy(typeof(ReadOnlySpanCountMarshaller<SpeakerArrangement>), CountName = "numOuts")] ReadOnlySpan<SpeakerArrangement> outputs);

    HResult GetBusArrangement(BusDirection dir, int index, ref SpeakerArrangement arr);

    HResult CanProcessSampleSize(SymbolicSampleSize symbolicSampleSize);

    uint GetLatencySamples();

    HResult SetupProcessing(in ProcessSetup setup);

    HResult SetProcessing(bool state);

    HResult Process(in ProcessData data);

    uint GetTailSamples();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IAutomationState.html">GitHub Doc</a>
/// </summary>
[Guid("B4E8287F-1BB3-46AA-83A4-666768937BAB")]
[GeneratedFCom]
public partial interface IAutomationState : IUnknown
{

    HResult SetAutomationState(AutomationStates state);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IComponent.html">GitHub Doc</a>
/// </summary>
[Guid("E831FF31-F2D5-4301-928E-BBEE25697802")]
[GeneratedFCom]
public partial interface IComponent : IPluginBase
{

    HResult GetControllerClassId(out Guid classId);

    HResult SetIoMode(IoMode mode);

    int GetBusCount(MediaType type, BusDirection dir);

    HResult GetBusInfo(MediaType type, BusDirection dir, int index, out BusInfo bus);

    HResult GetRoutingInfo(in RoutingInfo inInfo, out RoutingInfo outInfo);

    HResult ActivateBus(MediaType type, BusDirection dir, int index, bool state);

    HResult SetActive(bool state);

    HResult SetState(IBStream state);

    HResult GetState(IBStream state);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IComponentHandler.html">GitHub Doc</a>
/// </summary>
[Guid("93A0BEA3-0BD0-45DB-8E89-0B0CC1E46AC6")]
[GeneratedFCom]
public partial interface IComponentHandler : IUnknown
{

    HResult BeginEdit(uint id);

    HResult PerformEdit(uint id, double valueNormalized);

    HResult EndEdit(uint id);

    HResult RestartComponent(RestartFlags flags);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IComponentHandler2.html">GitHub Doc</a>
/// </summary>
[Guid("F040B4B3-A360-45EC-ABCD-C045B4D5A2CC")]
[GeneratedFCom]
public partial interface IComponentHandler2 : IUnknown
{

    HResult SetDirty(bool state);

    HResult RequestOpenEditor([MarshalBy(typeof(Utf8Marshaller))] string name);

    HResult StartGroupEdit();

    HResult FinishGroupEdit();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IComponentHandler3.html">GitHub Doc</a>
/// </summary>
[Guid("69F11617-D26B-400D-A4B6-B9647B6EBBAB")]
[GeneratedFCom]
public partial interface IComponentHandler3 : IUnknown
{

    ComRef<IContextMenu> CreateContextMenu(IPlugView plugView, NullableIn<uint> paramId);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IComponentHandlerBusActivation.html">GitHub Doc</a>
/// </summary>
[Guid("067D02C1-5B4E-274D-A92D-90FD6EAF7240")]
[GeneratedFCom]
public partial interface IComponentHandlerBusActivation : IUnknown
{

    HResult RequestBusActivation(MediaType type, BusDirection dir, int index, bool state);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IComponentHandlerSystemTime.html">GitHub Doc</a>
/// </summary>
[Guid("F9E53056-D155-4CD5-B769-5E1B7B0F7745")]
[GeneratedFCom]
public partial interface IComponentHandlerSystemTime : IUnknown
{

    HResult GetSystemTime(out long systemTime);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IConnectionPoint.html">GitHub Doc</a>
/// </summary>
[Guid("70A4156F-6E6E-4026-9891-48BFAA60D8D1")]
[GeneratedFCom]
public partial interface IConnectionPoint : IUnknown
{

    HResult Connect(IConnectionPoint other);

    HResult Disconnect(IConnectionPoint other);

    HResult Notify(IMessage message);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IContextMenu.html">GitHub Doc</a>
/// </summary>
[Guid("2E93C863-0C9C-4588-97DB-ECF5AD17817D")]
[GeneratedFCom]
public partial interface IContextMenu : IUnknown
{

    int GetItemCount();

    HResult GetItem(int index, out ContextMenuItem item, out ComRef<IContextMenuTarget> target);

    HResult AddItem(in ContextMenuItem item, IContextMenuTarget target);

    HResult RemoveItem(in ContextMenuItem item, IContextMenuTarget target);

    HResult Popup(int x, int y);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IContextMenuTarget.html">GitHub Doc</a>
/// </summary>
[Guid("3CDF2E75-85D3-4144-BF86-D36BD7C4894D")]
[GeneratedFCom]
public partial interface IContextMenuTarget : IUnknown
{

    HResult ExecuteMenuItem(int tag);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IDataExchangeHandler.html">GitHub Doc</a>
/// </summary>
[Guid("36D551BD-6FF5-4F08-B48E-830D8BD5A03B")]
[GeneratedFCom]
public partial interface IDataExchangeHandler : IUnknown
{

    HResult OpenQueue(IAudioProcessor processor, uint blockSize, uint numBlocks, uint alignment, uint userContextId, out uint outId);

    HResult CloseQueue(uint queueId);

    HResult LockBlock(uint queueId, out DataExchangeBlock block);

    HResult FreeBlock(uint queueId, uint blockId, bool sendToController);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IDataExchangeReceiver.html">GitHub Doc</a>
/// </summary>
[Guid("45A759DC-84FA-4907-ABCB-61752FC786B6")]
[GeneratedFCom]
public partial interface IDataExchangeReceiver : IUnknown
{

    void QueueOpened(uint userContextId, uint blockSize, out bool dispatchOnBackgroundThread);

    void QueueClosed(uint userContextId);

    void OnDataExchangeBlocksReceived(uint userContextId, [MarshalBy(typeof(ReadOnlySpanCountMarshaller<DataExchangeBlock>), CountName = "numBlocks", CountFront = true)] ReadOnlySpan<DataExchangeBlock> blocks, bool onBackgroundThread);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IEditController.html">GitHub Doc</a>
/// </summary>
[Guid("DCD7BBE3-7742-448D-A874-AACC979C759E")]
[GeneratedFCom]
public partial interface IEditController : IPluginBase
{

    HResult SetComponentState(IBStream state);

    HResult SetState(IBStream state);

    HResult GetState(IBStream state);

    int GetParameterCount();

    HResult GetParameterInfo(int paramIndex, out ParameterInfo info);

    HResult GetParamStringByValue(uint id, double valueNormalized, [MarshalBy(typeof(String128Marshaller))] out string text);

    HResult GetParamValueByString(uint id, string text, out double valueNormalized);

    double NormalizedParamToPlain(uint id, double valueNormalized);

    double PlainParamToNormalized(uint id, double plainValue);

    double GetParamNormalized(uint id);

    HResult SetParamNormalized(uint id, double value);

    HResult SetComponentHandler(IComponentHandler handler);

    ComRef<IPlugView>? CreateView([MarshalBy(typeof(Utf8Marshaller))] string name);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IEditController2.html">GitHub Doc</a>
/// </summary>
[Guid("7F4EFE59-F320-4967-AC27-A3AEAFB63038")]
[GeneratedFCom]
public partial interface IEditController2 : IUnknown
{

    HResult SetKnobMode(KnobMode mode);

    HResult OpenHelp(bool onlyCheck);

    HResult OpenAboutBox(bool onlyCheck);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IEditControllerHostEditing.html">GitHub Doc</a>
/// </summary>
[Guid("C1271208-7059-4098-B9DD-34B36BB0195E")]
[GeneratedFCom]
public partial interface IEditControllerHostEditing : IUnknown
{

    HResult BeginEditFromHost(uint paramId);

    HResult EndEditFromHost(uint paramId);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IEventList.html">GitHub Doc</a>
/// </summary>
partial struct EventList;

[Guid("3A2C4214-3463-49FE-B2C4-F397B9695A44")]
[GeneratedFCom(true)]
public partial interface IEventList : IUnknown
{

    int GetEventCount();

    HResult GetEvent(int index, out Event e);

    HResult AddEvent(in Event e);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IHostApplication.html">GitHub Doc</a>
/// </summary>
[Guid("58E595CC-DB2D-4969-8B6A-AF8C36A664E5")]
[GeneratedFCom]
public partial interface IHostApplication : IUnknown
{

    HResult GetName([MarshalBy(typeof(String128Marshaller))] out string name);

    HResult CreateInstance(in Guid cid, in Guid iid, out nint obj);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IInfo.html">GitHub Doc</a>
/// </summary>
[Guid("7D34A9B4-89CA-45F4-9284-A9FD4DD9C906")]
[GeneratedFCom]
public partial interface IInfo : IUnknown
{

    HResult GetVariationsInfo(int busIndex, short channel, out ClassificationVariations info);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IInfoListener.html">GitHub Doc</a>
/// </summary>
[Guid("0F194781-8D98-4ADA-BBA0-C1EFC011D8D0")]
[GeneratedFCom]
public partial interface IInfoListener : IUnknown
{

    HResult SetChannelContextInfos(IAttributeList list);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IInterAppAudioHost.html">GitHub Doc</a>
/// </summary>
[Guid("0CE5743D-68DF-415E-AE28-5BD4E2CDC8FD")]
[GeneratedFCom]
public partial interface IInterAppAudioHost : IUnknown
{

    HResult GetScreenSize(out ViewRect size, out float scale);

    HResult ConnectedToHost();

    HResult SwitchToHost();

    HResult SendRemoteControlEvent(uint audioEvent);

    HResult GetHostIcon(out nint icon);

    HResult ScheduleEventFromUI(in Event audioEvent);

    ComRef<IInterAppAudioPresetManager> CreatePresetManager(in Guid cid);

    HResult ShowSettingsView();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IInterAppAudioPresetManager.html">GitHub Doc</a>
/// </summary>
[Guid("ADE6FCC4-46C9-4E1D-B3B4-9A80C93FEFDD")]
[GeneratedFCom]
public partial interface IInterAppAudioPresetManager : IUnknown
{

    HResult RunLoadPresetBrowser();

    HResult RunSavePresetBrowser();

    HResult LoadNextPreset();

    HResult LoadPreviousPreset();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IKeyswitchController.html">GitHub Doc</a>
/// </summary>
[Guid("1F2F76D3-BFFB-4B96-B995-27A55EBCCEF4")]
[GeneratedFCom]
public partial interface IKeyswitchController : IUnknown
{

    int GetKeyswitchCount(int busIndex, short channel);

    HResult GetKeyswitchInfo(int busIndex, short channel, int keySwitchIndex, out KeyswitchInfo info);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IMessage.html">GitHub Doc</a>
/// </summary>
[Guid("936F033B-C6C0-47DB-BB08-82F813C1E613")]
[GeneratedFCom]
public partial interface IMessage : IUnknown
{

    [return: MarshalBy(typeof(Utf8Marshaller))]
    string GetMessageId();

    void SetMessageId([MarshalBy(typeof(Utf8Marshaller))] string id);

    [return: MarshalBy(typeof(PointerMarshaller<AttributeList>))]
    AttributeList GetAttributes();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IMidiLearn.html">GitHub Doc</a>
/// </summary>
[Guid("6B2449CC-4197-40B5-AB3C-79DAC5FE5C86")]
[GeneratedFCom]
public partial interface IMidiLearn : IUnknown
{

    HResult OnLiveMidiControllerInput(int busIndex, short channel, ControllerNumber midiCC);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IMidiLearn2.html">GitHub Doc</a>
/// </summary>
[Guid("F07E498A-7886-4327-8B43-1CEDA3C553FC")]
[GeneratedFCom]
public partial interface IMidiLearn2 : IUnknown
{

    HResult OnLiveMidi2ControllerInput(int index, byte channel, Midi2Controller midiCC);

    HResult OnLiveMidi1ControllerInput(int index, byte channel, ControllerNumber midiCC);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IMidiMapping.html">GitHub Doc</a>
/// </summary>
[Guid("DF0FF9F7-49B7-4669-B63A-B7327ADBF5E5")]
[GeneratedFCom]
public partial interface IMidiMapping : IUnknown
{

    HResult GetMidiControllerAssignment(int busIndex, short channel, ControllerNumber midiControllerNumber, out uint id);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IMidiMapping2.html">GitHub Doc</a>
/// </summary>
[Guid("6DE14B88-03F9-4F09-A255-2F0F9326593E")]
[GeneratedFCom]
public partial interface IMidiMapping2 : IUnknown
{

    uint GetNumMidi2ControllerAssignments(BusDirection direction);

    [CustomMarshal]
    HResult GetMidi2ControllerAssignments(BusDirection direction, [MarshalBy(typeof(NativeArrayMarshaller<Midi2ControllerParamIdAssignment>))] Span<Midi2ControllerParamIdAssignment> list);

    uint GetNumMidi1ControllerAssignments(BusDirection direction);

    [CustomMarshal]
    HResult GetMidi1ControllerAssignments(BusDirection direction, [MarshalBy(typeof(NativeArrayMarshaller<Midi1ControllerParamIdAssignment>))] Span<Midi1ControllerParamIdAssignment> list);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1INoteExpressionController.html">GitHub Doc</a>
/// </summary>
[Guid("B7F8F859-4123-4872-9116-95814F3721A3")]
[GeneratedFCom]
public partial interface INoteExpressionController : IUnknown
{

    int GetNoteExpressionCount(int busIndex, short channel);

    HResult GetNoteExpressionInfo(int busIndex, short channel, int noteExpressionIndex, out NoteExpressionTypeInfo info);

    HResult GetNoteExpressionStringByValue(int busIndex, short channel, NoteExpressionTypeId id, double valueNormalized, out String128 text);

    HResult GetNoteExpressionValueByString(int busIndex, short channel, NoteExpressionTypeId id, string text, out double valueNormalized);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1INoteExpressionPhysicalUIMapping.html">GitHub Doc</a>
/// </summary>
[Guid("B03078FF-94D2-4AC8-90CC-D303D4133324")]
[GeneratedFCom]
public partial interface INoteExpressionPhysicalUIMapping : IUnknown
{

    [CustomMarshal]
    HResult GetPhysicalUIMapping(int busIndex, short channel, [MarshalBy(typeof(NativeArrayMarshaller<PhysicalUIMap>))] Span<PhysicalUIMap> list);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IParameterChanges.html">GitHub Doc</a>
/// </summary>
partial struct ParameterChanges;

[Guid("A4779663-0BB6-4A56-B443-84A8466FEB9D")]
[GeneratedFCom(true)]
public partial interface IParameterChanges : IUnknown
{

    int GetParameterCount();

    [return: MarshalBy(typeof(PointerMarshaller<ParamValueQueue>))]
    ParamValueQueue GetParameterData(int index);

    [return: MarshalBy(typeof(PointerMarshaller<ParamValueQueue>))]
    ParamValueQueue AddParameterData(in uint id, out int index);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IParameterFinder.html">GitHub Doc</a>
/// </summary>
[Guid("0F618302-215D-4587-A512-073C77B9D383")]
[GeneratedFCom]
public partial interface IParameterFinder : IUnknown
{

    HResult FindParameter(int xPos, int yPos, out uint resultTag);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IParameterFunctionName.html">GitHub Doc</a>
/// </summary>
[Guid("6D21E1DC-9119-9D4B-A2A0-2FEF6C1AE55C")]
[GeneratedFCom]
public partial interface IParameterFunctionName : IUnknown
{

    HResult GetParameterIdFromFunctionName(int unitId, [MarshalBy(typeof(Utf8Marshaller))] string functionName, ref uint paramId);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IParamValueQueue.html">GitHub Doc</a>
/// </summary>
partial struct ParamValueQueue;

[Guid("01263A18-ED07-4F6F-98C9-D3564686F9BA")]
[GeneratedFCom(true)]
public partial interface IParamValueQueue : IUnknown
{

    uint GetParameterId();

    int GetPointCount();

    HResult GetPoint(int index, out int sampleOffset, out double value);

    HResult AddPoint(int sampleOffset, double value, out int index);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IPlugInterfaceSupport.html">GitHub Doc</a>
/// </summary>
[Guid("4FB58B9E-9EAA-4E0F-AB36-1C1CCCB56FEA")]
[GeneratedFCom]
public partial interface IPlugInterfaceSupport : IUnknown
{

    HResult IsPlugInterfaceSupported(in Guid _iid);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IPrefetchableSupport.html">GitHub Doc</a>
/// </summary>
[Guid("8AE54FDA-E930-46B9-A285-55BCDC98E21E")]
[GeneratedFCom]
public partial interface IPrefetchableSupport : IUnknown
{

    HResult GetPrefetchableSupport(out PrefetchableSupport prefetchable);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IProcessContextRequirements.html">GitHub Doc</a>
/// </summary>
[Guid("2A654303-EF76-4E3D-95B5-FE83730EF6D0")]
[GeneratedFCom]
public partial interface IProcessContextRequirements : IUnknown
{

    ProcessContextRequirementFlags GetProcessContextRequirements();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IProgramListData.html">GitHub Doc</a>
/// </summary>
[Guid("8683B01F-7B35-4F70-A265-1DEC353AF4FF")]
[GeneratedFCom]
public partial interface IProgramListData : IUnknown
{

    HResult ProgramDataSupported(int listId);

    HResult GetProgramData(int listId, int programIndex, IBStream data);

    HResult SetProgramData(int listId, int programIndex, IBStream data);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IProgress.html">GitHub Doc</a>
/// </summary>
[Guid("00C9DC5B-9D90-4254-91A3-88C8B4E91B69")]
[GeneratedFCom]
public partial interface IProgress : IUnknown
{

    HResult Start(ProgressType type, string optionalDescription, out ulong outId);

    HResult Update(ulong id, double normValue);

    HResult Finish(ulong id);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IRemapParamID.html">GitHub Doc</a>
/// </summary>
[Guid("2B88021E-6286-B646-B49D-F76A5663061C")]
[GeneratedFCom]
public partial interface IRemapParamId : IUnknown
{

    HResult GetCompatibleParamId(in Guid pluginToReplaceUid, uint oldParamId, out uint newParamId);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IStreamAttributes.html">GitHub Doc</a>
/// </summary>
[Guid("D6CE2FFC-EFAF-4B8C-9E74-F1BB12DA44B4")]
[GeneratedFCom]
public partial interface IStreamAttributes : IUnknown
{

    HResult GetFileName([MarshalBy(typeof(String128Marshaller))] out string name);

    [return: MarshalBy(typeof(PointerMarshaller<AttributeList>))]
    AttributeList GetAttributes();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1ITestPlugProvider.html">GitHub Doc</a>
/// </summary>
[Guid("86BE70EE-4E99-430F-978F-1E6ED68FB5BA")]
[GeneratedFCom]
public partial interface ITestPlugProvider : IUnknown
{

    ComRef<IComponent> GetComponent();

    ComRef<IEditController> GetController();

    HResult ReleasePlugIn(IComponent component, IEditController controller);

    HResult GetSubCategories(IStringResult result);

    [CustomMarshal]
    HResult GetComponentUid([MarshalBy(typeof(FuidMarshaller))] out Guid uid);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1ITestPlugProvider2.html">GitHub Doc</a>
/// </summary>
[Guid("C7C75364-7B83-43AC-A449-5B0A3E5A46C7")]
[GeneratedFCom]
public partial interface ITestPlugProvider2 : ITestPlugProvider
{

    [return: MarshalBy(typeof(PointerMarshaller<PluginFactory>))]
    PluginFactory GetPluginFactory();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1ITransportControl.html">GitHub Doc</a>
/// </summary>
[Guid("D752F52D-0043-48A0-B431-B045F0DCA49C")]
[GeneratedFCom]
public partial interface ITransportControl : IUnknown
{

    HResult RequestAction(TransportControlAction action, NullableIn<TransportPosition> position);

    HResult IsActionSupported(TransportControlAction action);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IUnitData.html">GitHub Doc</a>
/// </summary>
[Guid("6C389611-D391-455D-B870-B83394A0EFDD")]
[GeneratedFCom]
public partial interface IUnitData : IUnknown
{

    HResult UnitDataSupported(int unitId);

    HResult GetUnitData(int unitId, IBStream data);

    HResult SetUnitData(int unitId, IBStream data);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IUnitHandler.html">GitHub Doc</a>
/// </summary>
[Guid("4B5147F8-4654-486B-8DAB-30BA163A3C56")]
[GeneratedFCom]
public partial interface IUnitHandler : IUnknown
{

    HResult NotifyUnitSelection(int unitId);

    HResult NotifyProgramListChange(int listId, int programIndex);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IUnitHandler2.html">GitHub Doc</a>
/// </summary>
[Guid("F89F8CDF-699E-4BA5-96AA-C9A481452B01")]
[GeneratedFCom]
public partial interface IUnitHandler2 : IUnknown
{

    HResult NotifyUnitByBusChange();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IUnitInfo.html">GitHub Doc</a>
/// </summary>
[Guid("3D4BD6B5-913A-4FD2-A886-E768A5EB92C1")]
[GeneratedFCom]
public partial interface IUnitInfo : IUnknown
{

    int GetUnitCount();

    HResult GetUnitInfo(int unitIndex, out UnitInfo info);

    int GetProgramListCount();

    HResult GetProgramListInfo(int listIndex, out ProgramListInfo info);

    HResult GetProgramName(int listId, int programIndex, [MarshalBy(typeof(String128Marshaller))] out string name);

    HResult GetProgramInfo(int listId, int programIndex, [MarshalBy(typeof(Utf8Marshaller))] string attributeId, [MarshalBy(typeof(String128Marshaller))] out string attributeValue);

    HResult HasProgramPitchNames(int listId, int programIndex);

    HResult GetProgramPitchName(int listId, int programIndex, short midiPitch, [MarshalBy(typeof(String128Marshaller))] out string name);

    int GetSelectedUnit();

    HResult SelectUnit(int unitId);

    HResult GetUnitByBus(MediaType type, BusDirection dir, int busIndex, int channel, out int unitId);

    HResult SetUnitProgramData(int listOrUnitId, int programIndex, IBStream data);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IVst3ToAAXWrapper.html">GitHub Doc</a>
/// </summary>
[Guid("6D319DC6-60C5-6242-B32C-951B93BEF4C6")]
[GeneratedFCom]
public partial interface IVst3ToAaxWrapper : IUnknown
{
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IVst3ToAUWrapper.html">GitHub Doc</a>
/// </summary>
[Guid("A3B8C6C5-C095-4688-B091-6F0BB697AA44")]
[GeneratedFCom]
public partial interface IVst3ToAuwrapper : IUnknown
{
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IVst3ToVst2Wrapper.html">GitHub Doc</a>
/// </summary>
[Guid("29633AEC-1D1C-47E2-BB85-B97BD36EAC61")]
[GeneratedFCom]
public partial interface IVst3ToVst2Wrapper : IUnknown
{
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IVst3WrapperMPESupport.html">GitHub Doc</a>
/// </summary>
[Guid("44149067-42CF-4BF9-8800-B750F7359FE3")]
[GeneratedFCom]
public partial interface IVst3WrapperMpeSupport : IUnknown
{

    HResult EnableMPEInputProcessing(bool state);

    HResult SetMPEInputDeviceSettings(int masterChannel, int memberBeginChannel, int memberEndChannel);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IXmlRepresentationController.html">GitHub Doc</a>
/// </summary>
[Guid("A81A0471-48C3-4DC4-AC30-C9E13C8393D5")]
[GeneratedFCom]
public partial interface IXmlRepresentationController : IUnknown
{

    HResult GetXmlRepresentationStream(in RepresentationInfo info, IBStream stream);
}
