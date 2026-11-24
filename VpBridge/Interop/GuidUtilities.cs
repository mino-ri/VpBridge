namespace VpBridge.Interop;

internal static class GuidUtilities
{
    public static Guid CrossPlatform(this in Guid guid)
    {
        return OperatingSystem.IsWindows() ? guid : new Guid(guid.ToByteArray(), true);
    }
}
