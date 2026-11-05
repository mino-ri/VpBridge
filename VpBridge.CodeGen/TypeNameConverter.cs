namespace VpBridge.CodeGen;

internal partial class TypeNameConverter(Dictionary<string, TypeMappingInfo> customTypeMappings)
{
    private readonly TypeMapper _typeMapper = new(customTypeMappings);

    public TypeInfo ParseTypeInfo(string type, ParameterDirection direction)
    {
        var pointerCount = type.Count(c => c is '*' or '&');
        var referenceCount = type.Count(c => c is '&');
        type = type.Replace("*", "").Replace("&", "").Trim();

        // Check for custom type mapping with MarshalAs attribute
        string? customAttribute = null;
        if (_typeMapper.GetTypeMappingInfo(type + "*") is { } pointerTypeMappingInfo)
        {
            // Update the type with custom mapping
            type = pointerTypeMappingInfo.TargetType;
            customAttribute = pointerTypeMappingInfo.Attribute;
            pointerCount += pointerTypeMappingInfo.PointerLevel;
            if (pointerTypeMappingInfo.PointerLevel > 0)
            {
                // 配列型 (TUID など) への参照は、配列の先頭ポインターと同じ ABI になるため、参照分のポインターレベルを加算しない
                pointerCount -= referenceCount;
            }
        }
        else if (_typeMapper.GetTypeMappingInfo(type) is { } typeMappingInfo)
        {
            // Update the type with custom mapping
            type = typeMappingInfo.TargetType;
            customAttribute = typeMappingInfo.Attribute;
            pointerCount += typeMappingInfo.PointerLevel;
            if (typeMappingInfo.PointerLevel > 0)
            {
                // 配列型 (TUID など) への参照は、配列の先頭ポインターと同じ ABI になるため、参照分のポインターレベルを加算しない
                pointerCount -= referenceCount;
            }
        }

        if (pointerCount > 0 && type.StartsWith('I') && type.Length > 1 && char.IsUpper(type[1]))
        {
            // COM インターフェイスは参照型のため、ポインターレベルを1下げる
            pointerCount--;
        }

        if (type == "void")
        {
            direction = ParameterDirection.ByVal;
        }
        else if (pointerCount == 1 && direction != ParameterDirection.ByVal)
        {
            // ref / in / out パラメータに置き換えるため、ポインターレベルを下げる
            pointerCount--;
        }
        else if (pointerCount == 0)
        {
            direction = ParameterDirection.ByVal;
        }

        return new TypeInfo
        {
            Type = type,
            PointerSuffix = PointerTexts.TryGetValue(pointerCount, out var suffix) ? suffix : new string('*', pointerCount),
            CustomAttribute = customAttribute,
            Direction = direction,
        };
    }

    private static readonly Dictionary<int, string?> PointerTexts = new()
    {
        [0] = null,
        [1] = "*",
        [2] = "**",
    };
}
