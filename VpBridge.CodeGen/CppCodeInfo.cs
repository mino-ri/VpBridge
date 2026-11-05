namespace VpBridge.CodeGen;

class InterfaceInfo
{
    public required string Name { get; init; }
    public required string BaseClass { get; init; }
    public required string Guid { get; init; }
    public required List<MethodInfo> Methods { get; init; }
}

class StructInfo
{
    public required string Name { get; init; }
    public required List<FieldInfo> Fields { get; init; }
    public required bool IsUnion { get; init; }
    public required int PackSize { get; init; }
}

class EnumInfo
{
    public required string Name { get; init; }
    public required List<EnumValueInfo> Values { get; init; }
    public required bool IsFlags { get; init; }
    public required string? BaseType { get; init; }  // e.g., "int", "uint32", etc.
}

class FieldInfo
{
    public required string Type { get; init; }
    public required string Name { get; init; }
    public required bool IsPointer { get; init; }
    public required int PointerLevel { get; init; }  // 0 = not a pointer, 1 = *, 2 = **, etc.
    public required bool IsArray { get; init; }
    public string? ArraySize { get; init; }
}

class EnumValueInfo
{
    public required string Name { get; init; }
    public string? Value { get; init; }
}

class MethodInfo
{
    public required TypeInfo ReturnType { get; init; }
    public required string Name { get; init; }
    public required List<ParameterInfo> Parameters { get; init; }
}

class ParameterInfo
{
    public required string Name { get; init; }
    public required TypeInfo Type { get; init; }
}

class TypeInfo
{
    public required string Type { get; init; }
    public bool IsPointer => PointerSuffix is { };
    public required string? PointerSuffix { get; init; }
    public required string? CustomAttribute { get; init; }
    public required ParameterDirection Direction { get; init; }
}

enum ParameterDirection
{
    ByVal,
    InRef,
    OutRef,
    Ref,
}
