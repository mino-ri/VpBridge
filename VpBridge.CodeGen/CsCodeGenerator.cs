using System.Text.RegularExpressions;

namespace VpBridge.CodeGen;

partial class CsCodeGenerator(Dictionary<string, TypeMappingInfo> customTypeMappings, Dictionary<string, MemberMappingInfo> customMemberMappings)
{
    private readonly TypeMapper _typeMapper = new(customTypeMappings);

    public void GenerateCSharpFile(IEnumerable<InterfaceInfo> interfaces, string outputDir)
    {
        using var sb = new StringWriter { NewLine = "\n" };
        sb.WriteLine("using System.Runtime.InteropServices;");
        sb.WriteLine("using VpBridge.Interop;");
        sb.WriteLine("using VpBridge.SourceGen;");
        sb.WriteLine();
        sb.WriteLine("namespace VpBridge;");

        foreach (var interfaceInfo in interfaces)
        {
            GenerateInterfaceFile(sb, interfaceInfo);
        }

        var fileName = outputDir + "Interfaces.cs";
        File.WriteAllText(fileName, sb.ToString());
        Console.WriteLine($"  Generated: {fileName}");
    }

    public void GenerateCSharpFile(IEnumerable<StructInfo> structs, string outputDir)
    {
        using var sb = new StringWriter { NewLine = "\n" };
        sb.WriteLine("using System.Runtime.InteropServices;");
        sb.WriteLine("using VpBridge.Interop;");
        sb.WriteLine("using VpBridge.SourceGen;");
        sb.WriteLine();
        sb.WriteLine("namespace VpBridge;");

        foreach (var structInfo in structs)
        {
            GenerateStructFile(sb, structInfo);
        }

        var fileName = outputDir + $"Structs.cs";
        File.WriteAllText(fileName, sb.ToString());
        Console.WriteLine($"  Generated: {fileName}");
    }

    public void GenerateCSharpFile(IEnumerable<EnumInfo> enums, string outputDir)
    {
        using var sb = new StringWriter { NewLine = "\n" };
        sb.WriteLine("namespace VpBridge;");

        foreach (var enumInfo in enums)
        {
            GenerateEnumFile(sb, enumInfo);
        }

        var fileName = outputDir + $"Enums.cs";
        File.WriteAllText(fileName, sb.ToString());
        Console.WriteLine($"  Generated: {fileName}");
    }

    private void GenerateInterfaceFile(StringWriter sb, InterfaceInfo interfaceInfo)
    {
        var typeMappingInfo = _typeMapper.GetTypeMappingInfo(interfaceInfo.Name);
        var access = typeMappingInfo?.Access ?? "public";
        if (access == "never") return;

        sb.WriteLine();

        GenerateXmlDocComment(sb, $"See <a href=\"https://steinbergmedia.github.io/vst3_doc/vstinterfaces/classSteinberg_1_1Vst_1_1{interfaceInfo.Name}.html\">GitHub Doc</a>", "");

        var useStruct = typeMappingInfo?.UseStruct ?? false;
        var interfaceName = typeMappingInfo?.TargetType ?? interfaceInfo.Name;
        if (useStruct)
        {
            sb.WriteLine($"partial struct {interfaceName[1..]};");
            sb.WriteLine();
        }

        sb.WriteLine($"[Guid(\"{interfaceInfo.Guid}\")]");
        sb.WriteLine(useStruct ? "[GeneratedFCom(true)]" : "[GeneratedFCom]");

        sb.Write($"{access} partial interface {interfaceName}");
        var baseName = _typeMapper.GetTypeMappingInfo(interfaceInfo.BaseClass)?.TargetType ?? interfaceInfo.BaseClass;
        sb.Write($" : {baseName}");
        sb.WriteLine();
        sb.WriteLine("{");

        // Generate methods
        foreach (var method in interfaceInfo.Methods)
        {
            GenerateMethod(sb, interfaceInfo.Name, method);
        }

        sb.WriteLine("}");
    }

    private void GenerateMethod(StringWriter sb, string interfaceName, MethodInfo method)
    {
        sb.WriteLine();

        var memberPath = $"{interfaceName}.{method.Name}";
        var customMappnig = customMemberMappings.GetValueOrDefault(memberPath);
        if (customMappnig is { Attribute: { } attr })
        {
            sb.WriteLine($"    {attr}");
        }

        if (string.IsNullOrEmpty(customMappnig?.MemberType) &&
            !string.IsNullOrEmpty(method.ReturnType.CustomAttribute))
        {
            sb.WriteLine($"    {method.ReturnType.CustomAttribute.Replace("[", "[return: ")}");
        }

        var returnType = customMappnig?.MemberType ?? GenerateCSharpName(method.ReturnType, false);
        var methodName = MapMemberName(memberPath, method.Name);
        sb.Write($"    {returnType} {methodName}(");

        var paramList = new List<string>();
        foreach (var param in method.Parameters)
        {
            if (GenerateParameter(memberPath, param) is { } paramStr)
                paramList.Add(paramStr);
        }

        sb.Write(string.Join(", ", paramList));
        sb.WriteLine(");");
    }

    private string MapMemberName(string memberPath, string name)
    {
        return customMemberMappings.GetValueOrDefault(memberPath)?.MemberName ?? ToPascalCase(name);
    }

    private static string ToPascalCase(string name)
    {
        return string.IsNullOrEmpty(name)
            ? name
            : char.ToUpper(name[0]) + name[1..];
    }

    private string? GenerateParameter(string methodPath, ParameterInfo param)
    {
        var parts = new List<string>();
        var customMappnig = customMemberMappings.GetValueOrDefault($"{methodPath}.{param.Name}");
        if (customMappnig?.Access == "never") return null;
        if (!string.IsNullOrEmpty(customMappnig?.MemberType))
        {
            if (!string.IsNullOrEmpty(customMappnig.Attribute))
            {
                parts.Add(customMappnig.Attribute);
            }

            parts.Add(customMappnig.MemberType);
        }
        else
        {
            if (!string.IsNullOrEmpty(param.Type.CustomAttribute))
            {
                parts.Add(param.Type.CustomAttribute);
            }

            parts.Add(GenerateCSharpName(param.Type, true));
        }


        parts.Add(param.Name switch
        {
            "char" => "character",
            "string" => "text",
            "event" => "audioEvent",
            _ => customMappnig?.MemberName ?? param.Name,
        });

        return string.Join(" ", parts);
    }

    private static string GenerateCSharpName(TypeInfo typeInfo, bool isParameter)
    {
        var parts = new List<string>();

        // Get the mapped type (already mapped in ParseParameter if custom mapping exists)
        var csType = typeInfo.Type;

        // Direction
        if (typeInfo.Direction == ParameterDirection.OutRef)
        {
            parts.Add(isParameter ? "out" : "ref");
        }
        else if (typeInfo.Direction == ParameterDirection.Ref)
        {
            parts.Add("ref");
        }
        else if (typeInfo.Direction == ParameterDirection.InRef)
        {
            parts.Add(isParameter ? "in" : "ref readonly");
        }

        if (InterfaceNameRegex().IsMatch(csType) && (typeInfo.Direction == ParameterDirection.OutRef || !isParameter))
        {
            csType = $"ComRef<{csType}>";
        }

        if (typeInfo.PointerSuffix is { })
        {
            csType += typeInfo.PointerSuffix;
        }

        // Type and name
        parts.Add(csType);

        return string.Join(" ", parts);
    }

    private void GenerateStructFile(StringWriter sb, StructInfo structInfo)
    {
        var access = customTypeMappings.GetValueOrDefault(structInfo.Name)?.Access ?? "public";
        if (access == "never") return;

        sb.WriteLine();
        GenerateXmlDocComment(sb, $"See <a href=\"https://steinbergmedia.github.io/vst3_doc/vstinterfaces/structSteinberg_1_1Vst_1_1{structInfo.Name}.html\">GitHub Doc</a>", "");

        // Struct attributes
        if (structInfo.IsUnion)
        {
            sb.WriteLine("[StructLayout(LayoutKind.Explicit)]");
        }
        else if (structInfo.PackSize != 0)
        {
            sb.WriteLine($"[StructLayout(LayoutKind.Sequential, Pack = {structInfo.PackSize})]");
        }
        else
        {
            sb.WriteLine("[StructLayout(LayoutKind.Sequential)]");
        }

        var modifiers = access.Split([' '], StringSplitOptions.RemoveEmptyEntries);
        if (structInfo.Fields.Any(f => f.IsPointer))
        {
            modifiers =
            [
                modifiers[0],
                "unsafe",
                ..modifiers[1..]
            ];
        }

        var structName = _typeMapper.MapType(structInfo.Name);
        sb.WriteLine($"{string.Join(' ', modifiers)} partial struct {structName}");
        sb.WriteLine("{");

        foreach (var field in structInfo.Fields)
        {
            GenerateField(sb, field, customMemberMappings.GetValueOrDefault($"{structInfo.Name}.{field.Name}"), structInfo.IsUnion);
        }

        sb.WriteLine("}");
    }

    private void GenerateField(StringWriter sb, FieldInfo field, MemberMappingInfo? mappingInfo, bool isUnion)
    {
        if (mappingInfo?.Access == "never") return;

        sb.WriteLine();

        if (isUnion)
        {
            sb.WriteLine("    [FieldOffset(0)]");
        }

        if (!string.IsNullOrEmpty(mappingInfo?.Attribute))
        {
            sb.WriteLine($"    {mappingInfo.Attribute}");
        }

        string csType;
        if (mappingInfo?.MemberType is { } customType)
        {
            csType = customType;
        }
        else
        {
            csType = _typeMapper.MapType(field.Type);
            if (field.IsPointer && field.PointerLevel > 0)
            {
                csType += new string('*', field.PointerLevel);
            }

            // 固定長配列には「要素型 + 長さ」を出力する。基本的にマッピング必須
            if (field.IsArray && !string.IsNullOrEmpty(field.ArraySize))
            {
                csType += field.ArraySize;
            }
        }

        var fieldName = mappingInfo?.MemberName ?? field.Name;
        sb.WriteLine($"    {mappingInfo?.Access ?? "public"} {csType} {fieldName};");
    }

    private void GenerateEnumFile(StringWriter sb, EnumInfo enumInfo)
    {
        var access = customTypeMappings.GetValueOrDefault(enumInfo.Name)?.Access ?? "public";
        if (access == "never") return;

        sb.WriteLine();

        if (enumInfo.IsFlags)
        {
            sb.WriteLine("[Flags]");
        }

        var enumName = _typeMapper.MapType(enumInfo.Name);

        var baseTypeStr = "";
        if (customTypeMappings.GetValueOrDefault(enumInfo.Name)?.BaseType is { } baseType && baseType != "")
        {
            baseTypeStr = $" : {baseType}";
        }
        else if (!string.IsNullOrEmpty(enumInfo.BaseType))
        {
            var mappedBaseType = _typeMapper.MapType(enumInfo.BaseType);
            baseTypeStr = $" : {mappedBaseType}";
        }

        sb.WriteLine($"{access} enum {enumName}{baseTypeStr}");
        sb.WriteLine("{");

        if (enumInfo.IsFlags && !HasZeroValue(enumInfo.Values))
        {
            sb.WriteLine("    None = 0,");
        }

        for (int i = 0; i < enumInfo.Values.Count; i++)
        {
            var value = enumInfo.Values[i];
            GenerateEnumValue(sb, enumInfo.Name, value, i == enumInfo.Values.Count - 1);
        }

        sb.WriteLine("}");
    }

    private void GenerateEnumValue(StringWriter sb, string enumName, EnumValueInfo valueInfo, bool isLast)
    {
        // Convert enum value name to PascalCase (remove k prefix)
        var enumValueName = ConvertEnumValueName(enumName, valueInfo.Name);

        // Enum value with optional explicit value
        if (!string.IsNullOrEmpty(valueInfo.Value))
        {
            // Also convert enum references in the value expression
            var convertedValue = ConvertEnumReferencesInExpression(valueInfo.Value);
            sb.Write($"    {enumValueName} = {convertedValue}");
        }
        else
        {
            sb.Write($"    {enumValueName}");
        }

        // Add comma unless it's the last value
        if (!isLast)
        {
            sb.WriteLine(",");
        }
        else
        {
            sb.WriteLine();
        }
    }

    private void GenerateXmlDocComment(StringWriter sb, string? comment, string indent)
    {
        if (string.IsNullOrWhiteSpace(comment)) return;

        sb.WriteLine($"{indent}/// <summary>");
        var commentLines = comment.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in commentLines)
        {
            var trimmed = line.Trim().TrimStart('<').Trim().Replace("&", "&amp;");
            if (!string.IsNullOrWhiteSpace(trimmed))
            {
                sb.WriteLine($"{indent}/// {trimmed}");
            }
        }
        sb.WriteLine($"{indent}/// </summary>");
    }

    private string ConvertEnumValueName(string enumName, string name)
    {
        if (customMemberMappings.GetValueOrDefault($"{enumName}.{name}")?.MemberName is { } memberName)
        {
            return memberName;
        }

        // Remove 'k' prefix if it's followed by an uppercase letter
        return name.StartsWith('k') && name.Length > 1 && char.IsUpper(name[1]) ? name[1..] : name;
    }

    private static string ConvertEnumReferencesInExpression(string expression)
    {
        // Replace enum value references like kIsDisabled with IsDisabled
        // Match words starting with 'k' followed by uppercase letter
        return NameRegex().Replace(expression, "$1");
    }

    private static bool HasZeroValue(List<EnumValueInfo> values)
    {
        foreach (var value in values)
        {
            // Check if value is explicitly 0
            if (value.Value == "0")
                return true;

            // Check if it's the first value without explicit value (defaults to 0)
            if (values.IndexOf(value) == 0 && string.IsNullOrEmpty(value.Value))
                return true;
        }

        return false;
    }

    [GeneratedRegex(@"\bk([A-Z]\w*)")]
    private static partial Regex NameRegex();

    [GeneratedRegex(@"^I[A-Z]")]
    private static partial Regex InterfaceNameRegex();
}
