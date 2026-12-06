using Microsoft.CodeAnalysis;

namespace VpBridge.ModelGenerator;

[Generator]
public partial class ModelSourceGenerator : IIncrementalGenerator
{
    private const string VstModelAttributeName = "VpBridge.Metadata.VstModelAttribute";
    private const string VstUnitAttributeName = "VpBridge.Metadata.VstUnitAttribute";
    private const string VstParameterAttributeName = "VpBridge.Metadata.VstParameterAttribute";
    private const string VstBoolParameterAttributeName = "VpBridge.Metadata.VstBoolParameterAttribute";
    private const string VstStringListParameterAttributeName = "VpBridge.Metadata.VstStringListParameterAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(c =>
        {
            c.AddEmbeddedAttributeDefinition();
            c.AddSource("GeneratedAttribute.g.cs", AttributeCode);
        });

        var input = context.SyntaxProvider.ForAttributeWithMetadataName(
            VstModelAttributeName,
            static (nome, _) => true,
            GetInputInfo);

        context.RegisterSourceOutput(input, Emit);
    }

    private const string AttributeCode = """
        #nullable enable
        using System;

        namespace VpBridge.Metadata;
        
        [Flags]
        internal enum VstParameterFlags : int
        {
            None = 0,
            CanAutomate = 1 << 0,
            IsReadOnly = 1 << 1,
            IsWrapAround = 1 << 2,
            IsList = 1 << 3,
            IsHidden = 1 << 4,
            IsProgramChange = 1 << 15,
            IsBypass = 1 << 16,
        }
        
        [AttributeUsage(AttributeTargets.Class)]
        [global::Microsoft.CodeAnalysis.Embedded]
        internal sealed class VstModelAttribute(string modelName, Type definitionType) : Attribute()
        {
            public Type DefinitionType => definitionType;
            public string ModelName => modelName;
        }
        
        [AttributeUsage(AttributeTargets.Property)]
        [global::Microsoft.CodeAnalysis.Embedded]
        internal sealed class VstUnitAttribute(uint id, uint parameterIdOffset) : Attribute()
        {
            public uint Id => id;
            public uint ParameterIdOffset => parameterIdOffset;
        }
        
        [AttributeUsage(AttributeTargets.Property)]
        [global::Microsoft.CodeAnalysis.Embedded]
        internal sealed class VstParameterAttribute(uint id, double defaultValue, double minimum, double maximum) : Attribute()
        {
            public string? Title { get; set; }
            public string? ShortTitle { get; set; }
            public string? Units { get; set; }
            public int StepCount { get; set; }
            public VstParameterFlags Flags { get; set; } = VstParameterFlags.CanAutomate;
            public byte DigitCount { get; set; }
        
            public uint Id => id;
            public double Minimum => minimum;
            public double Maximum => maximum;
            public double DefaultValue => defaultValue;
        }
        
        [AttributeUsage(AttributeTargets.Property)]
        [global::Microsoft.CodeAnalysis.Embedded]
        internal sealed class VstBoolParameterAttribute(uint id, bool defaultValue) : Attribute()
        {
            public string? Title { get; set; }
            public string? ShortTitle { get; set; }
            public string? Units { get; set; }
            public VstParameterFlags Flags { get; set; } = VstParameterFlags.CanAutomate;
        
            public bool DefaultValue => defaultValue;
            public uint Id => id;
        }
        
        [AttributeUsage(AttributeTargets.Property)]
        [global::Microsoft.CodeAnalysis.Embedded]
        internal sealed class VstStringListParameterAttribute(uint id) : Attribute()
        {
            public int SelectedItem { get; set; }
            public string? Title { get; set; }
            public string? ShortTitle { get; set; }
            public string? Units { get; set; }
            public VstParameterFlags Flags { get; set; } = VstParameterFlags.CanAutomate | VstParameterFlags.IsList;
        
            public uint Id => id;
        }
        """;
}
