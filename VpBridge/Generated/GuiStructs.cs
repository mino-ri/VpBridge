using System.Runtime.InteropServices;
using VpBridge.Interop;
using VpBridge.SourceGen;

namespace VpBridge;

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1ViewRect.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public partial struct ViewRect
{

    public int Left;

    public int Top;

    public int Right;

    public int Bottom;
}
