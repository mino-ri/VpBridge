using System.Text;
using System.Text.RegularExpressions;

namespace VpBridge.CodeGen;

partial class CppHeaderLoader(Dictionary<string, TypeMappingInfo> customTypeMappings)
{
    private readonly TypeNameConverter _typeNameConverter = new(customTypeMappings);

    public IEnumerable<InterfaceInfo> LoadInterfaces(string headerPath)
    {
        var content = File.ReadAllText(headerPath);
        return ParseInterfaces(content);
    }

    public IEnumerable<StructInfo> LoadStructs(string headerPath)
    {
        var content = File.ReadAllText(headerPath);
        return ParseStructs(content);
    }

    public IEnumerable<EnumInfo> LoadEnums(string headerPath)
    {
        var content = File.ReadAllText(headerPath);
        return ParseEnums(content);
    }

    private List<InterfaceInfo> ParseInterfaces(string content)
    {
        // Keep original content with comments for later extraction
        var originalContent = content;

        // Remove C++ comments for parsing structure
        content = RemoveComments(content);
        var interfaces = new List<InterfaceInfo>();

        foreach (Match classMatch in ClassRegex.Matches(content))
        {
            var className = classMatch.Groups[1].Value;
            var baseClass = classMatch.Groups[2].Value;

            // Extract class body by counting braces
            int startPos = classMatch.Index + classMatch.Length;
            var classBody = ExtractClassBody(content, startPos);

            // Find the same position in original content and extract class body with comments
            var originalClassMatch = Regex.Match(originalContent, $@"class\s+{Regex.Escape(className)}\s*:\s*public\s+{Regex.Escape(baseClass)}\s*\{{");
            string originalClassBody = "";
            if (originalClassMatch.Success)
            {
                int originalStartPos = originalClassMatch.Index + originalClassMatch.Length;
                originalClassBody = ExtractClassBody(originalContent, originalStartPos);
            }

            // Look for DECLARE_CLASS_IID
            var iidPattern = $@"DECLARE_CLASS_IID\s*\(\s*{className}\s*,\s*0x([0-9A-Fa-f]+)\s*,\s*0x([0-9A-Fa-f]+)\s*,\s*0x([0-9A-Fa-f]+)\s*,\s*0x([0-9A-Fa-f]+)\s*\)";
            var iidMatch = Regex.Match(content, iidPattern);

            if (!iidMatch.Success)
            {
                // Skip if no GUID found
                continue;
            }

            var guid = FormatGuid(iidMatch.Groups[1].Value, iidMatch.Groups[2].Value, iidMatch.Groups[3].Value, iidMatch.Groups[4].Value);
            var methods = ParseMethods(classBody, originalClassBody);

            interfaces.Add(new InterfaceInfo
            {
                Name = className,
                BaseClass = baseClass,
                Guid = guid,
                Methods = methods
            });
        }

        return interfaces;
    }

    private static string ExtractClassBody(string content, int startPos)
    {
        int braceCount = 1;
        int currentPos = startPos;
        var sb = new StringBuilder();

        while (currentPos < content.Length && braceCount > 0)
        {
            char c = content[currentPos];

            if (c == '{')
            {
                braceCount++;
            }
            else if (c == '}')
            {
                braceCount--;
                if (braceCount == 0)
                {
                    break;
                }
            }

            sb.Append(c);
            currentPos++;
        }

        return sb.ToString();
    }

    private List<MethodInfo> ParseMethods(string classBody, string originalClassBody)
    {
        var methods = new List<MethodInfo>();
        foreach (Match methodMatch in VirtualMethodRegex.Matches(classBody))
        {
            var returnType = methodMatch.Groups[1].Value.Trim();
            var methodName = methodMatch.Groups[2].Value;
            var parametersStr = methodMatch.Groups[3].Value;

            var parameters = ParseParameters(parametersStr);

            methods.Add(new MethodInfo
            {
                ReturnType = _typeNameConverter.ParseTypeInfo(returnType, ParameterDirection.ByVal),
                Name = methodName,
                Parameters = parameters,
            });
        }

        return methods;
    }

    private List<ParameterInfo> ParseParameters(string parametersStr)
    {
        var parameters = new List<ParameterInfo>();

        if (string.IsNullOrWhiteSpace(parametersStr))
        {
            return parameters;
        }

        // Split parameters by comma, but be careful with nested types
        var paramParts = SplitParameters(parametersStr);

        foreach (var paramStr in paramParts)
        {
            var param = ParseParameter(paramStr.Trim());
            if (param != null)
            {
                parameters.Add(param);
            }
        }

        return parameters;
    }

    private static List<string> SplitParameters(string parametersStr)
    {
        var parts = new List<string>();
        var current = new StringBuilder();
        int depth = 0;

        foreach (char c in parametersStr)
        {
            switch (c)
            {
                case '(' or '<' or '[':
                    depth++;
                    break;
                case ')' or '>' or ']':
                    depth--;
                    break;
                case ',' when depth == 0:
                    parts.Add(current.ToString());
                    current.Clear();
                    continue;
            }

            current.Append(c);
        }

        if (current.Length > 0)
        {
            parts.Add(current.ToString());
        }

        return parts;
    }

    private ParameterInfo? ParseParameter(string paramStr)
    {
        if (string.IsNullOrWhiteSpace(paramStr))
        {
            return null;
        }

        // Remove default arguments (e.g., = nullptr, = 0)
        paramStr = DefaultArgumentRegex.Replace(paramStr, "").Trim();

        var direction = ParameterDirection.ByVal;
        // Remove comments like /*in*/, /*out*/, /*inout*/
        var commentMatch = InOutCommentRegex.Match(paramStr);
        if (commentMatch.Success)
        {
            var comment = commentMatch.Value.ToLower();
            direction =
                comment.Contains("inout") ? ParameterDirection.Ref
                : comment.Contains("out") ? ParameterDirection.OutRef
                : comment.Contains("in") ? ParameterDirection.InRef
                : ParameterDirection.ByVal;
        }

        paramStr = InOutCommentRegex.Replace(paramStr, "").Trim();

        // Parse type and name
        // Handle pointers and references
        if (paramStr.Contains("const"))
        {
            direction = ParameterDirection.InRef;
        }

        paramStr = paramStr.Replace("const", "");

        // Split into type and name
        var parts = paramStr.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 1)
        {
            return null;
        }

        string type;
        string name;

        if (parts.Length == 1)
        {
            // Only type, no name
            type = parts[0];
            name = "param";
        }
        else
        {
            // Last part is name, rest is type
            name = parts[^1];
            type = string.Join(" ", parts[..^1]);
        }

        return new ParameterInfo
        {
            Type = _typeNameConverter.ParseTypeInfo(type, direction),
            Name = name,
        };
    }

    private static string RemoveComments(string content)
    {
        // Remove single-line comments
        content = SingleLineCommentRegex.Replace(content, "");

        // Remove multi-line comments (but keep /*in*/, /*out*/ in method signatures temporarily)
        // We'll handle this more carefully
        var result = new StringBuilder();
        int i = 0;
        while (i < content.Length)
        {
            if (i < content.Length - 1 && content[i] == '/' && content[i + 1] == '*')
            {
                int end = content.IndexOf("*/", i + 2);
                if (end != -1)
                {
                    // Check if it's a direction comment
                    var comment = content.Substring(i, end - i + 2);
                    if (comment.Contains("in") || comment.Contains("out"))
                    {
                        result.Append(comment);
                    }
                    else
                    {
                        result.Append(' ');
                    }
                    i = end + 2;
                    continue;
                }
            }
            result.Append(content[i]);
            i++;
        }

        return result.ToString();
    }

    private static string FormatGuid(string l1, string l2, string l3, string l4)
    {
        // Convert from C++ INLINE_UID format to C# GUID format
        // 0xE831FF31, 0xF2D54301, 0x928EBBEE, 0x25697802
        // to E831FF31-F2D5-4301-928E-BBEE25697802

        var part1 = l1.PadLeft(8, '0');
        var part2_1 = l2.PadLeft(8, '0')[..4];
        var part2_2 = l2.PadLeft(8, '0')[4..8];
        var part3_1 = l3.PadLeft(8, '0')[..4];
        var part3_2 = l3.PadLeft(8, '0')[4..8];
        var part4 = l4.PadLeft(8, '0');

        return $"{part1}-{part2_1}-{part2_2}-{part3_1}-{part3_2}{part4}".ToUpper();
    }

    private List<StructInfo> ParseStructs(string content)
    {
        var packSize = content.Contains("#include \"pluginterfaces/base/falignpush.h\"") ? 16 : 0;
        var originalContent = content;
        content = RemoveComments(content);
        var structs = new List<StructInfo>();
        _nestedUnions.Clear();
        _nestedEnums.Clear();

        // Match both struct and union
        var matches = StructRegex.Matches(content);

        foreach (Match match in matches)
        {
            var kind = match.Groups[1].Value; // "struct" or "union"
            var structName = match.Groups[2].Value;
            var isUnion = kind == "union";

            // Extract struct body
            int startPos = match.Index + match.Length;
            var structBody = ExtractClassBody(content, startPos);

            // Find the same position in original content
            var originalMatch = Regex.Match(originalContent,
                $@"{Regex.Escape(kind)}\s+{Regex.Escape(structName)}\s*\{{");
            string originalStructBody = "";
            if (originalMatch.Success)
            {
                int originalStartPos = originalMatch.Index + originalMatch.Length;
                originalStructBody = ExtractClassBody(originalContent, originalStartPos);
            }

            // Extract nested enums from struct body
            ExtractNestedEnums(structBody, originalStructBody);

            // Parse fields (this may populate _nestedUnions)
            var fields = ParseFields(structBody, originalStructBody, packSize);

            structs.Add(new StructInfo
            {
                Name = structName,
                Fields = fields,
                IsUnion = isUnion,
                PackSize = packSize,
            });
        }

        // Add nested unions to the output
        structs.AddRange(_nestedUnions);

        return structs;
    }

    private void ExtractNestedEnums(string structBody, string originalStructBody)
    {
        foreach (Match match in EnumRegex.Matches(structBody))
        {
            var enumName = match.Groups[1].Value;
            var baseType = match.Groups[2].Success ? match.Groups[2].Value : null;

            // Extract enum body
            int startPos = match.Index + match.Length;
            var enumBody = ExtractClassBody(structBody, startPos);

            // Find the same position in original content
            var originalMatch = Regex.Match(originalStructBody,
                $@"enum\s+{Regex.Escape(enumName)}\s*(?::\s*\w+)?\s*\{{");
            string originalEnumBody = "";
            if (originalMatch.Success)
            {
                int originalStartPos = originalMatch.Index + originalMatch.Length;
                originalEnumBody = ExtractClassBody(originalStructBody, originalStartPos);
            }

            // Check if it's a flags enum (contains <<)
            var isFlags = enumBody.Contains("<<") || originalEnumBody.Contains("<<");

            // Parse enum values
            var values = ParseEnumValues(originalEnumBody);

            _nestedEnums.Add(new EnumInfo
            {
                Name = enumName,
                Values = values,
                IsFlags = isFlags,
                BaseType = baseType
            });
        }
    }

    private readonly List<StructInfo> _nestedUnions = [];

    private List<FieldInfo> ParseFields(string structBody, string originalStructBody, int packSize)
    {
        var fields = new List<FieldInfo>();

        // First, detect and extract nested anonymous unions (but don't add to fields yet - preserve order)
        FieldInfo? unionField = null;
        var unionMatch = NestedUnionRegex.Match(structBody);
        var unionPosition = unionMatch.Success ? unionMatch.Index : -1;

        if (unionMatch.Success)
        {
            var unionBody = unionMatch.Groups[1].Value;
            var unionFieldMatches = UnionFieldRegex.Matches(unionBody);
            string unionName = "UnionType";

            if (unionFieldMatches.Count > 0)
            {
                var fieldNames = unionFieldMatches.Cast<Match>()
                    .Select(m => m.Groups[3].Value)
                    .ToList();

                if (fieldNames.Count > 1)
                {
                    var baseName = fieldNames[0];
                    baseName = BaseNameRegex.Replace(baseName, "");
                    unionName = ToPascalCase(baseName);
                }
                else
                {
                    unionName = ToPascalCase(fieldNames[0]);
                }
            }

            // Parse union fields
            var unionFields = new List<FieldInfo>();
            foreach (Match fieldMatch in unionFieldMatches)
            {
                var fullLine = fieldMatch.Value;
                var fieldDetailMatch = UnionFieldRegex.Match(fullLine);

                if (fieldDetailMatch.Success)
                {
                    var type = fieldDetailMatch.Groups[1].Value.Trim();
                    var pointers = fieldDetailMatch.Groups[2].Value;
                    var name = fieldDetailMatch.Groups[3].Value;

                    // Don't append pointers to type - keep them separate for proper type mapping
                    unionFields.Add(new FieldInfo
                    {
                        Type = type,
                        Name = ToPascalCase(name),
                        IsPointer = pointers.Length > 0,
                        PointerLevel = pointers.Length,
                        IsArray = false,
                    });
                }
            }

            // Create nested union struct
            _nestedUnions.Add(new StructInfo
            {
                Name = unionName,
                Fields = unionFields,
                IsUnion = true,
                PackSize = packSize,
            });

            // Create field of union type (will be added later in correct position)
            unionField = new FieldInfo
            {
                Type = unionName,
                Name = unionName,
                IsPointer = false,
                PointerLevel = 0,
                IsArray = false,
            };

            // Remove union from struct body for further processing
            structBody = NestedUnionRegex.Replace(structBody, "UNION_PLACEHOLDER;");
        }

        // Match field declarations
        // Handle: type name; type* name; type name[size]; type** name;
        var lines = structBody.Split('\n');

        foreach (var line in lines)
        {
            // Check if this is the union placeholder
            if (line.Contains("UNION_PLACEHOLDER"))
            {
                if (unionField != null)
                {
                    fields.Add(unionField);
                }
                continue;
            }

            var match = FieldRegex.Match(line);
            if (match.Success)
            {
                var type = match.Groups[1].Value.Trim();
                var pointers = match.Groups[2].Value;
                var name = match.Groups[3].Value;
                var arrayPart = match.Groups[4].Value;

                var isPointer = pointers.Length > 0;
                var isArray = !string.IsNullOrEmpty(arrayPart);
                string? arraySize = null;

                if (isArray)
                {
                    // Extract array size from [size]
                    arraySize = arrayPart.Trim('[', ']').Trim();
                }

                fields.Add(new FieldInfo
                {
                    Type = type,
                    Name = ToPascalCase(name),
                    IsPointer = isPointer,
                    PointerLevel = pointers.Length,
                    IsArray = isArray,
                    ArraySize = arraySize,
                });
            }
        }

        return fields;
    }

    private static string ToPascalCase(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;

        // Remove common prefixes (k, m_, s_)
        if (name.StartsWith('k') && name.Length > 1 && char.IsUpper(name[1]))
        {
            return name[1..];
        }

        if ((name.StartsWith("m_") || name.StartsWith("s_")) && name.Length > 2)
        {
            name = name[2..];
        }

        // Capitalize first letter
        return char.ToUpper(name[0]) + name[1..];
    }

    private readonly List<EnumInfo> _nestedEnums = [];

    [GeneratedRegex(@"enum\s+(\w+)\s*(?::\s*(\w+))?\s*\{")]
    private static partial Regex EnumRegex2 { get; }

    private List<EnumInfo> ParseEnums(string content)
    {
        var originalContent = content;
        content = RemoveComments(content);
        var enums = new List<EnumInfo>();

        // Match enum declarations: enum Name { ... };
        // Also handle: enum Name : type { ... };
        var matches = EnumRegex2.Matches(content);

        foreach (Match match in matches)
        {
            var enumName = match.Groups[1].Value;
            var baseType = match.Groups[2].Success ? match.Groups[2].Value : null;

            // Extract enum body
            int startPos = match.Index + match.Length;
            var enumBody = ExtractClassBody(content, startPos);

            // Find the same position in original content
            var originalMatch = Regex.Match(originalContent,
                $@"enum\s+{Regex.Escape(enumName)}\s*(?::\s*\w+)?\s*\{{");
            string originalEnumBody = "";
            if (originalMatch.Success)
            {
                int originalStartPos = originalMatch.Index + originalMatch.Length;
                originalEnumBody = ExtractClassBody(originalContent, originalStartPos);
            }

            // Check if it's a flags enum (contains <<)
            var isFlags = enumBody.Contains("<<") || originalEnumBody.Contains("<<");

            // Parse enum values
            var values = ParseEnumValues(originalEnumBody);

            enums.Add(new EnumInfo
            {
                Name = enumName,
                Values = values,
                IsFlags = isFlags,
                BaseType = baseType
            });
        }

        // Add nested enums from structs (populated by ParseStructs)
        enums.AddRange(_nestedEnums);

        return enums;
    }

    private static List<EnumValueInfo> ParseEnumValues(string originalEnumBody)
    {
        var values = new List<EnumValueInfo>();

        // Remove all comments from the enum body for clean parsing
        var cleanedBody = RemoveAllComments(originalEnumBody);

        // Remove closing brace and semicolons
        cleanedBody = CloseBodyRegex.Replace(cleanedBody, "");

        // Split by comma to get individual values
        var parts = cleanedBody.Split(',');

        foreach (var part in parts)
        {
            var trimmed = part.Trim();

            if (string.IsNullOrEmpty(trimmed))
                continue;

            // Parse: NAME or NAME = value
            var valuePattern = @"^(\w+)\s*(?:=\s*(.+))?$";
            var match = Regex.Match(trimmed, valuePattern, RegexOptions.Singleline);

            if (match.Success)
            {
                var name = match.Groups[1].Value.Trim();
                var value = match.Groups[2].Success ? match.Groups[2].Value.Trim() : null;

                // Skip if name is empty
                if (string.IsNullOrEmpty(name))
                    continue;

                values.Add(new EnumValueInfo
                {
                    Name = name,
                    Value = value,
                });
            }
        }

        return values;
    }

    private static string RemoveAllComments(string text)
    {
        // Remove multi-line comments
        text = MultiLineCommentRegex.Replace(text, " ");
        // Remove single-line comments
        text = SingleLineCommentRegex.Replace(text, "");
        return text;
    }

    [GeneratedRegex(@"enum\s+(\w+)\s*(?::\s*(\w+))?\s*\{")]
    private static partial Regex EnumRegex { get; }
    [GeneratedRegex(@"union\s*\{([^}]+)\}\s*;", RegexOptions.Singleline)]
    private static partial Regex NestedUnionRegex { get; }
    [GeneratedRegex(@"([\w:]+)\s*(\*{0,2})\s+(\w+)\s*;")]
    private static partial Regex UnionFieldRegex { get; }
    [GeneratedRegex(@"virtual\s+(?:const\s+)?([\w:]+(?:\s*\*+)?)\s*PLUGIN_API\s+(\w+)\s*\(([^)]*(?:\([^)]*\)[^)]*)*)\)\s*({ return nullptr; }|(?:const\s+)?=\s*0)", RegexOptions.Singleline)]
    private static partial Regex VirtualMethodRegex { get; }
    [GeneratedRegex(@"class\s+(\w+)\s*:\s*public\s+(\w+)\s*\{")]
    private static partial Regex ClassRegex { get; }
    [GeneratedRegex(@"(struct|union)\s+(\w+)\s*\{")]
    private static partial Regex StructRegex { get; }
    [GeneratedRegex(@"\d+$")]
    private static partial Regex BaseNameRegex { get; }
    [GeneratedRegex(@"[};]+")]
    private static partial Regex CloseBodyRegex { get; }
    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex MultiLineCommentRegex { get; }
    [GeneratedRegex(@"//.*?$", RegexOptions.Multiline)]
    private static partial Regex SingleLineCommentRegex { get; }
    [GeneratedRegex(@"^\s*(?:const\s+)?([\w:]+)\s*(\*{0,2})\s+(\w+)\s*(\[[\w\s:]*\])?(\s*\{[\w\s:]*\})?\s*;", RegexOptions.Multiline)]
    private static partial Regex FieldRegex { get; }
    [GeneratedRegex(@"/\*.*?\*/")]
    private static partial Regex InOutCommentRegex { get; }
    [GeneratedRegex(@"=\s*[^,)]*$")]
    private static partial Regex DefaultArgumentRegex { get; }
}
