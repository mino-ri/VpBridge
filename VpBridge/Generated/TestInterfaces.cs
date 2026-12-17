using System.Runtime.InteropServices;
using VpBridge.Interop;
using VpBridge.SourceGen;

namespace VpBridge;

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1ITest.html">GitHub Doc</a>
/// </summary>
[Guid("FE64FC19-9568-4F53-AAA7-8DC87228338E")]
[GeneratedFCom]
public partial interface ITest : IUnknown
{

    bool Setup();

    bool Run(ITestResult testResult);

    bool Teardown();

    string GetDescription();
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1ITestFactory.html">GitHub Doc</a>
/// </summary>
[Guid("AB483D3A-1526-4650-BF86-EEF69A327A93")]
[GeneratedFCom]
public partial interface ITestFactory : IUnknown
{

    HResult CreateTests([MarshalBy(typeof(QueryInterfaceMarshaller<IUnknown>))] IUnknown context, ITestSuite parentSuite);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1ITestResult.html">GitHub Doc</a>
/// </summary>
[Guid("69796279-F651-418B-B24D-79B7D7C527F4")]
[GeneratedFCom]
public partial interface ITestResult : IUnknown
{

    void AddErrorMessage(string msg);

    void AddMessage(string msg);
}

/// <summary>
/// See <a href="https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1ITestSuite.html">GitHub Doc</a>
/// </summary>
[Guid("5CA7106F-9878-4AA5-B4D3-0D712F5F1498")]
[GeneratedFCom]
public partial interface ITestSuite : IUnknown
{

    HResult AddTest([MarshalBy(typeof(Utf8Marshaller))] string name, ITest test);

    HResult AddTestSuite([MarshalBy(typeof(Utf8Marshaller))] string name, ITestSuite testSuite);

    HResult SetEnvironment(ITest environment);
}
