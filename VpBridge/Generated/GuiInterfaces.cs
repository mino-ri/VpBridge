using System.Runtime.InteropServices;
using VpBridge.Interop;
using VpBridge.SourceGen;

namespace VpBridge;

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IEventHandler.html">GitHub Doc</a>
/// </summary>
[Guid("561E65C9-13A0-496F-813A-2C35654D7983")]
[GeneratedFCom]
public partial interface IEventHandler : IUnknown
{

    void OnFDIsSet(int fd);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IPlugFrame.html">GitHub Doc</a>
/// </summary>
[Guid("367FAF01-AFA9-4693-8D4D-A2A0ED0882A3")]
[GeneratedFCom]
public partial interface IPlugFrame : IUnknown
{

    HResult ResizeView(IPlugView view, in ViewRect newSize);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IPlugView.html">GitHub Doc</a>
/// </summary>
[Guid("5BC32507-D060-49EA-A615-1B522B755B29")]
[GeneratedFCom]
public partial interface IPlugView : IUnknown
{

    HResult IsPlatformTypeSupported([MarshalBy(typeof(Utf8Marshaller))] string type);

    HResult Attached(nint parent, [MarshalBy(typeof(Utf8Marshaller))] string type);

    HResult Removed();

    HResult OnWheel(float distance);

    HResult OnKeyDown(char key, VirtualKeyCode keyCode, KeyModifier modifiers);

    HResult OnKeyUp(char key, VirtualKeyCode keyCode, KeyModifier modifiers);

    HResult GetSize(out ViewRect size);

    HResult OnSize(in ViewRect newSize);

    HResult OnFocus(bool state);

    HResult SetFrame(IPlugFrame frame);

    HResult CanResize();

    HResult CheckSizeConstraint(ref ViewRect rect);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IPlugViewContentScaleSupport.html">GitHub Doc</a>
/// </summary>
[Guid("65ED9690-8AC4-4525-8AAD-EF7A72EA703F")]
[GeneratedFCom]
public partial interface IPlugViewContentScaleSupport : IUnknown
{

    HResult SetContentScaleFactor(float factor);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IRunLoop.html">GitHub Doc</a>
/// </summary>
[Guid("18C35366-9776-4F1A-9C5B-83857A871389")]
[GeneratedFCom]
public partial interface IRunLoop : IUnknown
{

    HResult RegisterEventHandler(IEventHandler handler, int fd);

    HResult UnregisterEventHandler(IEventHandler handler);

    HResult RegisterTimer(ITimerHandler handler, ulong milliseconds);

    HResult UnregisterTimer(ITimerHandler handler);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1ITimerHandler.html">GitHub Doc</a>
/// </summary>
[Guid("10BDD94F-4142-4774-821F-AD8FECA72CA9")]
[GeneratedFCom]
public partial interface ITimerHandler : IUnknown
{

    void OnTimer();
}
