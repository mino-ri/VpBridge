namespace VpBridge.CodeGen;

internal class MemberMappingInfo
{
    public string? MemberName { get; init; }
    public string? MemberType { get; init; }
    public string? Access {  get; init; }
    public string? Attribute { get; init; }

    public static MemberMappingInfo Ignore = new() { Access = "never" };
}
