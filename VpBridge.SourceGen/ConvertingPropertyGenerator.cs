using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace VpBridge.SourceGen;

[Generator(LanguageNames.CSharp)]
public class ConvertingPropertyGenerator : IIncrementalGenerator
{
    private const string ConverterAttributeName = "VpBridge.SourceGen.GeneratedConverterAttribute";
    private const string NativeArrayAttributeName = "VpBridge.SourceGen.NativeArrayAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(c =>
        {
            c.AddEmbeddedAttributeDefinition();
            c.AddSource("GeneratedConverterAttribute.g.cs", """
                using System;
                using System.Diagnostics;
                
                namespace VpBridge.SourceGen;

                [AttributeUsage(AttributeTargets.Field)]
                [Conditional("VP_BRIDGE_GENERATER_VISIBLE")]
                [global::Microsoft.CodeAnalysis.Embedded]
                internal sealed class GeneratedConverterAttribute(Type targetType) : Attribute
                {
                    public Type TargetType => targetType;
                }
                
                [AttributeUsage(AttributeTargets.Field)]
                [Conditional("VP_BRIDGE_GENERATER_VISIBLE")]
                [global::Microsoft.CodeAnalysis.Embedded]
                internal sealed class NativeArrayAttribute(string countName) : Attribute
                {
                    public string CountName => countName;
                }
                """);
        });

        var inputs = context.SyntaxProvider.CreateSyntaxProvider(
            // 属性付きのフィールドをひとつでも持つ構造体を仮に含む
            static (node, _) => node.IsKind(SyntaxKind.StructDeclaration) &&
                node.ChildNodes().Any(child => child.IsKind(SyntaxKind.FieldDeclaration) && child.ChildNodes().Any(c => c.IsKind(SyntaxKind.AttributeList))),
            GetInputInfo)
            .Where(input => !input.IsEmpty);

        context.RegisterSourceOutput(inputs, Emit);
    }

    private record class InputInfo(
        string Namespace,
        string TypeName,
        string TypeCategory,
        EquatableArray<ConvertFieldInfo> ConvertFields,
        EquatableArray<NativeArrayFieldInfo> NativeArrayFields
        )
    {
        public static InputInfo Default = new("", "", "", [], []);

        public bool IsEmpty => ConvertFields.Length == 0 && NativeArrayFields.Length == 0;
    }

    private record class ConvertFieldInfo(string FieldName, string ConvertingType);

    private record class NativeArrayFieldInfo(string FieldName, string CountFieldName, string ElementType, string CountType);

    private static InputInfo GetInputInfo(GeneratorSyntaxContext context, CancellationToken ct)
    {
        if (context.SemanticModel.GetDeclaredSymbol(context.Node, ct) is not INamedTypeSymbol typeSymbol)
        {
            return InputInfo.Default;
        }

        var convertFields = new List<ConvertFieldInfo>();
        var nativeArrayFields = new List<NativeArrayFieldInfo>();
        var allFieldTypes = typeSymbol.GetMembers().OfType<IFieldSymbol>().ToDictionary(s => s.Name, s => s.Type.ToDisplayString());

        foreach (var fieldSymbol in typeSymbol.GetMembers().OfType<IFieldSymbol>())
        {
            if (fieldSymbol.FindAttribute(ConverterAttributeName) is { } convertAttr &&
                convertAttr.ConstructorArguments[0].Value is INamedTypeSymbol convertType)
            {
                convertFields.Add(new(
                    FieldName: fieldSymbol.Name,
                    ConvertingType: convertType.ToDisplayString()));
            }

            if (fieldSymbol.FindAttribute(NativeArrayAttributeName) is { } arrayAttr &&
                arrayAttr.ConstructorArguments[0].Value is string countName)
            {
                nativeArrayFields.Add(new(
                    FieldName: fieldSymbol.Name,
                    CountFieldName: countName,
                    ElementType: fieldSymbol.Type.ToDisplayString().TrimEnd('*'),
                    CountType: allFieldTypes.TryGetValue(countName, out var countType) ? countType : "uint"));
            }
        }

        return new(
            Namespace: typeSymbol.ContainingNamespace.ToDisplayString(),
            TypeName: typeSymbol.Name,
            TypeCategory: typeSymbol.IsValueType ? "struct" : "class",
            [.. convertFields],
            [.. nativeArrayFields]);
    }

    private static void Emit(SourceProductionContext context, InputInfo info)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"#nullable enable");
        if (info.Namespace != "VpBridge")
        {
            sb.AppendLine("using VpBridge;");
            sb.AppendLine();
        }
        sb.AppendLine($"namespace {info.Namespace};");
        sb.AppendLine();
        sb.AppendLine($"partial {info.TypeCategory} {info.TypeName}");
        sb.AppendLine("{");

        var first = true;
        foreach (var convertField in info.ConvertFields)
        {
            if (first) first = false;
            else sb.AppendLine();

            sb.AppendLine($"    public {convertField.ConvertingType} {GetPropertyName(convertField.FieldName)}");
            sb.AppendLine($"    {{");
            sb.AppendLine($"        get => {convertField.FieldName};");
            sb.AppendLine($"        set => {convertField.FieldName} = value;");
            sb.AppendLine($"    }}");
        }

        foreach (var nativeArrayField in info.NativeArrayFields)
        {
            if (first) first = false;
            else sb.AppendLine();

            sb.AppendLine($"    public unsafe NativeArray<{nativeArrayField.ElementType}> {GetPropertyName(nativeArrayField.FieldName)}");
            sb.AppendLine($"    {{");
            sb.AppendLine($"        get => new({nativeArrayField.FieldName}, (uint){nativeArrayField.CountFieldName});");
            sb.AppendLine($"        set");
            sb.AppendLine($"        {{");
            sb.AppendLine($"            {nativeArrayField.FieldName} = value._first;");
            sb.AppendLine($"            {nativeArrayField.CountFieldName} = ({nativeArrayField.CountType})value._count;");
            sb.AppendLine($"        }}");
            sb.AppendLine($"    }}");
        }

        sb.AppendLine("}");

        context.AddSource($"{info.TypeName}.g.cs", sb.ToString());
    }

    private static string GetPropertyName(string fieldName)
    {
        var propertyName = fieldName.TrimStart('_');
        return propertyName.Substring(0, 1).ToUpper() + propertyName.Substring(1);
    }
}
