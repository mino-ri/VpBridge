using System.Runtime.InteropServices;
using VpBridge.Interop;
using VpBridge.SourceGen;

namespace VpBridge;

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1PClassInfo.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public partial struct PClassInfo
{

    public Guid Cid;

    public ClassCardinality Cardinality;

    [GeneratedConverter(typeof(string))]
    private Byte32 _category;

    [GeneratedConverter(typeof(string))]
    private Byte64 _name;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1PClassInfo2.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public partial struct PClassInfo2
{

    public Guid Cid;

    public ClassCardinality Cardinality;

    [GeneratedConverter(typeof(string))]
    private Byte32 _category;

    [GeneratedConverter(typeof(string))]
    private Byte64 _name;

    public ComponentFlags ClassFlags;

    [GeneratedConverter(typeof(string))]
    private Byte128 _subCategories;

    [GeneratedConverter(typeof(string))]
    private Byte64 _vendor;

    [GeneratedConverter(typeof(string))]
    private Byte64 _version;

    [GeneratedConverter(typeof(string))]
    private Byte64 _sdkVersion;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1PClassInfoW.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public partial struct PClassInfoW
{

    public Guid Cid;

    public ClassCardinality Cardinality;

    [GeneratedConverter(typeof(string))]
    private Byte32 _category;

    [GeneratedConverter(typeof(string))]
    private String64 _name;

    public uint ClassFlags;

    [GeneratedConverter(typeof(string))]
    private Byte128 _subCategories;

    [GeneratedConverter(typeof(string))]
    private String64 _vendor;

    [GeneratedConverter(typeof(string))]
    private String64 _version;

    [GeneratedConverter(typeof(string))]
    private String64 _sdkVersion;
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1PFactoryInfo.html">GitHub Doc</a>
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public partial struct PFactoryInfo
{

    [GeneratedConverter(typeof(string))]
    private Byte64 _vendor;

    [GeneratedConverter(typeof(string))]
    private Byte256 _url;

    [GeneratedConverter(typeof(string))]
    private Byte128 _email;

    public FactoryFlags Flags;
}
