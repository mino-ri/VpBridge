using System.Runtime.InteropServices;
using VpBridge.Interop;
using VpBridge.SourceGen;

namespace VpBridge;

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IAttributes.html">GitHub Doc</a>
/// </summary>
[Guid("FA1E32F9-CA6D-46F5-A982-F956B1191B58")]
[GeneratedFCom]
public partial interface IAttributes : IUnknown
{

    HResult Set([MarshalBy(typeof(Utf8Marshaller))] string attrId, in FVariant data);

    HResult Queue([MarshalBy(typeof(Utf8Marshaller))] string listId, in FVariant data);

    HResult SetBinaryData([MarshalBy(typeof(Utf8Marshaller))] string attrId, [MarshalBy(typeof(ReadOnlySpanSizeMarshaller<byte>), CountName = "bytes")] ReadOnlySpan<byte> data, bool copyBytes);

    HResult Get([MarshalBy(typeof(Utf8Marshaller))] string attrId, out FVariant data);

    HResult Unqueue([MarshalBy(typeof(Utf8Marshaller))] string listId, out FVariant data);

    int GetQueueItemCount([MarshalBy(typeof(Utf8Marshaller))] string attrId);

    HResult ResetQueue([MarshalBy(typeof(Utf8Marshaller))] string attrId);

    HResult ResetAllQueues();

    HResult GetBinaryData([MarshalBy(typeof(Utf8Marshaller))] string attrId, [MarshalBy(typeof(SpanSizeMarshaller<byte>), CountName = "bytes")] Span<byte> data);

    uint GetBinaryDataSize([MarshalBy(typeof(Utf8Marshaller))] string attrId);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IAttributes2.html">GitHub Doc</a>
/// </summary>
[Guid("1382126A-FECA-4871-97D5-2A45B042AE99")]
[GeneratedFCom]
public partial interface IAttributes2 : IAttributes
{

    int CountAttributes();

    [return: MarshalBy(typeof(Utf8Marshaller))]
    string GetAttributeId(int index);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IBStream.html">GitHub Doc</a>
/// </summary>
[Guid("C3BF6EA2-3099-4752-9B6B-F9901EE33E9B")]
[GeneratedFCom]
public partial interface IBStream : IUnknown
{

    HResult Read([MarshalBy(typeof(SpanSizeMarshaller<byte>), CountName = "numBytes")] Span<byte> buffer, NullableRef<int> numBytesRead);

    HResult Write([MarshalBy(typeof(ReadOnlySpanSizeMarshaller<byte>), CountName = "numBytes")] ReadOnlySpan<byte> buffer, NullableRef<int> numBytesWritten);

    HResult Seek(long pos, StreamSeekMode mode, NullableRef<long> result);

    HResult Tell(out long pos);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IPluginBase.html">GitHub Doc</a>
/// </summary>
[Guid("22888DDB-156E-45AE-8358-B34808190625")]
[GeneratedFCom]
public partial interface IPluginBase : IUnknown
{

    HResult Initialize([MarshalBy(typeof(QueryInterfaceMarshaller<IHostApplication>))] IHostApplication context);

    HResult Terminate();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IPluginFactory.html">GitHub Doc</a>
/// </summary>
partial struct PluginFactory;

[Guid("7A4D811C-5211-4A1F-AED9-D2EE0B43BF9F")]
[GeneratedFCom(true)]
public partial interface IPluginFactory : IUnknown
{

    HResult GetFactoryInfo(out PFactoryInfo info);

    int CountClasses();

    HResult GetClassInfo(int index, out PClassInfo info);

    HResult CreateInstance(in Guid cid, in Guid iid, out nint obj);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IPluginFactory2.html">GitHub Doc</a>
/// </summary>
[Guid("0007B650-F24B-4C0B-A464-EDB9F00B2ABB")]
[GeneratedFCom]
public partial interface IPluginFactory2 : IPluginFactory
{

    HResult GetClassInfo2(int index, out PClassInfo2 info);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IPluginFactory3.html">GitHub Doc</a>
/// </summary>
[Guid("4555A2AB-C123-4E57-9B12-291036878931")]
[GeneratedFCom]
public partial interface IPluginFactory3 : IPluginFactory2
{

    HResult GetClassInfoUnicode(int index, out PClassInfoW info);

    HResult SetHostContext([MarshalBy(typeof(QueryInterfaceMarshaller<IUnknown>))] IUnknown context);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1IStringResult.html">GitHub Doc</a>
/// </summary>
[Guid("550798BC-8720-49DB-8492-0A153B50B7A8")]
[GeneratedFCom]
public partial interface IStringResult : IUnknown
{

    void SetText([MarshalBy(typeof(Utf8Marshaller))] string text);
}
