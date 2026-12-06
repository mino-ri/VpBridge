using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace VpBridge.ModelGenerator;

public partial class ModelSourceGenerator
{
    private record class ModelInput(string Namespace, string ClassName, string ModelName, bool IsPublic, UnitInput Model);

    private record class UnitInput(
        string Name,
        string InterfaceName,
        string ClassName,
        uint Id,
        uint ParameterIdOffset,
        EquatableArray<ParameterInput> Parameters,
        EquatableArray<UnitInput> Units);

    private record class ParameterInput(
        ParameterType ParameterType,
        string Type,
        uint Id,
        string PropertyName,
        string Title,
        EquatableArray<string> List,
        string DefaultPlainValue,
        string? Minimum,
        string? Maximum,
        string? StepCount,
        string? DigitCount,
        string? ShortTitle,
        string? Units,
        string? ParameterFlags);

    private enum ParameterType
    {
        Numeric,
        Boolean,
        EnumList,
    }

    private static ModelInput GetInputInfo(GeneratorAttributeSyntaxContext context, CancellationToken ct)
    {
        var symbol = (INamedTypeSymbol)context.TargetSymbol;
        // 絞り込み条件により、必ずこの属性が存在する
        var attr = symbol.FindAttribute(VstModelAttributeName)!;
        var modelName = attr.ConstructorArguments[0].ToCSharpString() ?? $"\"{symbol.Name}\"";
        var modelDefinitionType = (INamedTypeSymbol)attr.ConstructorArguments[1].Value!;

        return new ModelInput(
            symbol.ContainingNamespace.ToDisplayString(),
            symbol.Name,
            modelName,
            symbol.DeclaredAccessibility == Accessibility.Public,
            GetUnitInput(modelDefinitionType, "", 0, 0, [])!);
    }

    private static UnitInput? GetUnitInput(
        INamedTypeSymbol typeSymbol,
        string name,
        uint id,
        uint parameterIdOffset,
        List<string> hierarchy)
    {
        var interfaceName = typeSymbol.ToDisplayString();
        // 自分自身を再帰的に含むような階層は構築できないが、手書きコードによって実装は可能なのでエラーとはしない
        if (hierarchy.Contains(interfaceName))
        {
            return null;
        }

        hierarchy.Add(interfaceName);
        var units = new List<UnitInput>();
        var parameters = new List<ParameterInput>();

        foreach (var prop in typeSymbol.GetMembers().OfType<IPropertySymbol>())
        {
            if (prop.IsStatic || !prop.IsAbstract && !prop.IsVirtual) continue;

            if (prop.FindAttribute(VstUnitAttributeName) is { } unitAttr)
            {
                if (GetUnitInput(
                    (INamedTypeSymbol)prop.Type, prop.Name,
                    (uint)unitAttr.ConstructorArguments[0].Value!,
                    (uint)unitAttr.ConstructorArguments[1].Value!,
                    hierarchy) is { } child)
                {
                    units.Add(child);
                }
            }
            else if (prop.FindAttribute(VstParameterAttributeName) is { } paramAttr)
            {
                parameters.Add(new ParameterInput(
                    ParameterType: ParameterType.Numeric,
                    Type: prop.Type.ToDisplayString(),
                    Id: (uint)paramAttr.ConstructorArguments[0].Value!,
                    PropertyName: prop.Name,
                    Title: paramAttr.NamedArguments.FindName("Title")?.ToCSharpString() ?? $"\"{prop.Name}\"",
                    List: [],
                    DefaultPlainValue: paramAttr.ConstructorArguments[1].ToCSharpString(),
                    Minimum: paramAttr.ConstructorArguments[2].ToCSharpString(),
                    Maximum: paramAttr.ConstructorArguments[3].ToCSharpString(),
                    StepCount: paramAttr.NamedArguments.FindName("StepCount")?.ToCSharpString(),
                    DigitCount: paramAttr.NamedArguments.FindName("DigitCount")?.ToCSharpString() ?? GetDefaultDigitCount(prop.Type),
                    ShortTitle: paramAttr.NamedArguments.FindName("ShortTitle")?.ToCSharpString(),
                    Units: paramAttr.NamedArguments.FindName("Units")?.ToCSharpString(),
                    ParameterFlags: paramAttr.NamedArguments.FindName("Flags")?.ToCSharpString()));
            }
            else if (prop.FindAttribute(VstBoolParameterAttributeName) is { } boolParamAttr)
            {
                parameters.Add(new ParameterInput(
                    ParameterType: ParameterType.Boolean,
                    Type: prop.Type.ToDisplayString(),
                    Id: (uint)boolParamAttr.ConstructorArguments[0].Value!,
                    PropertyName: prop.Name,
                    Title: boolParamAttr.NamedArguments.FindName("Title")?.ToCSharpString() ?? $"\"{prop.Name}\"",
                    List: [],
                    DefaultPlainValue: boolParamAttr.ConstructorArguments[1].ToCSharpString(),
                    Minimum: null,
                    Maximum: null,
                    StepCount: null,
                    DigitCount: null,
                    ShortTitle: boolParamAttr.NamedArguments.FindName("ShortTitle")?.ToCSharpString(),
                    Units: boolParamAttr.NamedArguments.FindName("Units")?.ToCSharpString(),
                    ParameterFlags: boolParamAttr.NamedArguments.FindName("Flags")?.ToCSharpString()));
            }
            else if (prop.FindAttribute(VstStringListParameterAttributeName) is { } listParamAttr)
            {
                parameters.Add(new ParameterInput(
                    ParameterType: ParameterType.EnumList,
                    Type: prop.Type.ToDisplayString(),
                    Id: (uint)listParamAttr.ConstructorArguments[0].Value!,
                    PropertyName: prop.Name,
                    Title: listParamAttr.NamedArguments.FindName("Title")?.ToCSharpString() ?? $"\"{prop.Name}\"",
                    List: GetEnumFields((INamedTypeSymbol)prop.Type),
                    DefaultPlainValue: listParamAttr.NamedArguments.FindName("SelectedItem")?.ToCSharpString() ?? "0",
                    Minimum: null,
                    Maximum: null,
                    StepCount: null,
                    DigitCount: null,
                    ShortTitle: listParamAttr.NamedArguments.FindName("ShortTitle")?.ToCSharpString(),
                    Units: listParamAttr.NamedArguments.FindName("Units")?.ToCSharpString(),
                    ParameterFlags: listParamAttr.NamedArguments.FindName("Flags")?.ToCSharpString()));
            }
        }

        hierarchy.RemoveAt(hierarchy.Count - 1);
        var className = (typeSymbol.Name.StartsWith("I") ? typeSymbol.Name.Substring(1) : typeSymbol.Name) + "Unit";
        return new UnitInput(name, interfaceName, className, id, parameterIdOffset, [.. parameters], [.. units]);
    }

    private static string? GetDefaultDigitCount(ITypeSymbol typeSymbol)
    {
        return typeSymbol.SpecialType switch
        {
            SpecialType.System_Byte or SpecialType.System_SByte or SpecialType.System_Int16 or SpecialType.System_UInt16 or
            SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64 => "0",
            _ => null,
        };
    }

    private static EquatableArray<string> GetEnumFields(INamedTypeSymbol enumType)
    {
        return [..enumType.GetMembers()
            .OfType<IFieldSymbol>()
            .Where(f => f.IsConst)
            .Select(s => s.Name)];
    }
}
