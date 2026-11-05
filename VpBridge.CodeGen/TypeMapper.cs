using System.Text.Encodings.Web;
using System.Text.Json;

namespace VpBridge.CodeGen;

class TypeMappingInfo
{
    public string TargetType { get; init; } = "";
    public string? Attribute { get; init; }
    public string? BaseType { get; init; }
    public string? Access { get; init; }
    public int PointerLevel { get; init; }
    public bool UseStruct { get; init; }

    internal static (Dictionary<string, TypeMappingInfo>, Dictionary<string, MemberMappingInfo>) LoadMappings(string jsonFilePath)
    {
        var jsonString = File.ReadAllText(jsonFilePath);
        var jsonDoc = JsonDocument.Parse(jsonString);
        var typeMappings = new Dictionary<string, TypeMappingInfo>();
        var memberMappings = new Dictionary<string, MemberMappingInfo>();

        foreach (var rootProperty in jsonDoc.RootElement.EnumerateObject())
        {
            if (rootProperty.Name == "types")
            {
                foreach (var property in rootProperty.Value.EnumerateObject())
                {
                    var sourceType = property.Name;
                    var value = property.Value;

                    if (value.ValueKind == JsonValueKind.String)
                    {
                        // Simple string mapping: "ParamID": "ParamId"
                        typeMappings[sourceType] = new TypeMappingInfo
                        {
                            TargetType = value.GetString()!
                        };
                    }
                    else if (value.ValueKind == JsonValueKind.Object)
                    {
                        // Object mapping with marshaling: "FIDString": { "name": "string", "marshalAs": "..." }
                        typeMappings[sourceType] = new TypeMappingInfo
                        {
                            TargetType = TryGetString(value, "name") ?? sourceType,
                            Attribute = TryGetString(value, "attribute"),
                            BaseType = TryGetString(value, "baseType"),
                            Access = TryGetString(value, "access"),
                            PointerLevel = value.TryGetProperty("pointerLevel", out var pointerLevelProp)
                                ? pointerLevelProp.GetInt32()
                                : 0,
                            UseStruct = value.TryGetProperty("useStruct", out var useStructProp) && useStructProp.GetBoolean(),
                        };
                    }
                    else if (value.ValueKind == JsonValueKind.Null)
                    {
                        typeMappings[sourceType] = new TypeMappingInfo
                        {
                            TargetType = sourceType,
                            Access = "never",
                        };
                    }
                }
            }
            else if (rootProperty.Name == "members")
            {
                foreach (var property in rootProperty.Value.EnumerateObject())
                {
                    var sourcePath = property.Name;
                    var value = property.Value;

                    if (value.ValueKind == JsonValueKind.Null)
                    {
                        memberMappings[sourcePath] = MemberMappingInfo.Ignore;
                    }
                    else if (value.ValueKind == JsonValueKind.String)
                    {
                        memberMappings[sourcePath] = new MemberMappingInfo
                        {
                            MemberName = value.GetString()!,
                        };
                    }
                    else if (value.ValueKind == JsonValueKind.Object)
                    {
                        memberMappings[sourcePath] = new MemberMappingInfo
                        {
                            MemberName = TryGetString(value, "name"),
                            MemberType = TryGetString(value, "type"),
                            Attribute = TryGetString(value, "attribute"),
                            Access = TryGetString(value, "access"),
                        };
                    }
                }
            }
        }
        using var file = File.Create(jsonFilePath);
        using var jsonWriter = new Utf8JsonWriter(file, new()
        {
            Indented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        });
        WriteSortedElement(jsonWriter, jsonDoc.RootElement);

        return (typeMappings, memberMappings);
    }

    private static string? TryGetString(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var prop)
                                ? prop.GetString()
                                : null;
    }

    public static void WriteSortedElement(Utf8JsonWriter writer, JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                writer.WriteStartObject();
                // プロパティ名を Unicode 順にソートして取得
                var sortedProperties = element.EnumerateObject()
                    .OrderBy(p => p.Name, StringComparer.Ordinal)
                    .ToList();

                foreach (var prop in sortedProperties)
                {
                    writer.WritePropertyName(prop.Name);
                    WriteSortedElement(writer, prop.Value);
                }
                writer.WriteEndObject();
                break;

            case JsonValueKind.Array:
                writer.WriteStartArray();
                foreach (var item in element.EnumerateArray())
                {
                    WriteSortedElement(writer, item);
                }
                writer.WriteEndArray();
                break;

            default:
                // その他の型（文字列、数値、真偽値、nullなど）はそのまま書き出す
                element.WriteTo(writer);
                break;
        }
    }
}

class TypeMapper(Dictionary<string, TypeMappingInfo>? customTypeMappings = null)
{
    public string MapType(string cppType)
    {
        // Clean up the type
        cppType = cppType.Trim();

        // Remove namespace qualifiers
        if (cppType.Contains("::"))
        {
            var parts = cppType.Split("::");
            cppType = parts[^1];
        }

        // Check custom mappings first
        if (customTypeMappings != null && customTypeMappings.TryGetValue(cppType, out var customMapping))
        {
            return customMapping.TargetType;
        }

        // Check if it's a known interface (starts with I and is uppercase)
        if (cppType.StartsWith('I') && cppType.Length > 1 && char.IsUpper(cppType[1]))
        {
            return cppType;
        }

        // Default: return as-is
        return cppType;
    }

    public TypeMappingInfo? GetTypeMappingInfo(string cppType)
    {
        // Clean up the type
        cppType = cppType.Trim();

        // Remove namespace qualifiers
        if (cppType.Contains("::"))
        {
            var parts = cppType.Split("::");
            cppType = parts[^1];
        }

        // Check custom mappings
        return customTypeMappings != null && customTypeMappings.TryGetValue(cppType, out var customMapping)
            ? customMapping
            : null;
    }
}
