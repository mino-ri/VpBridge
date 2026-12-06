# VpBridge.ModelGenerator

VpBridge.ModelGenerator is a code generator for parameters, units and models of VpBridge.

## Usages

```csharp
// Implementation class (The implementation is automatically generated)
[VstModel("Sample", typeof(ISampleModel))]
public partial class SampleModel;

// Interface that defines parameters
public interface ISampleModel
{
    [VstParameter(1, 0.5, 0.0, 1.0)]
    double Volume { get; }

    [VstStringListParameter(2)]
    DayOfWeek DayOfWeek { get; }

    [VstBoolParameter(3, true)]
    bool IsEnabled { get; }

    [VstUnit(1, 1)]
    IChildUnit Child { get; }
}

// Child unit
public interface IChildUnit
{
    [VstParameter(2, 0.5, 0.0, 1.0)]
    double Volume { get; }
}
```
