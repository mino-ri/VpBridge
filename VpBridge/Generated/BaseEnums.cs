namespace VpBridge;

public enum ClassCardinality
{
    ManyInstances = 0x7FFFFFFF
}

[Flags]
public enum FactoryFlags
{
    None = 0,
    ClassesDiscardable = 1 << 0,
    LicenseCheck = 1 << 1,
    ComponentNonDiscardable = 1 << 3,
    Unicode = 1 << 4
}

public enum StreamSeekMode
{
    Set = 0,
    Current,
    End
}

[Flags]
public enum KeyModifier : short
{
    None = 0,
    ShiftKey = 1 << 0,
    AlternateKey = 1 << 1,
    CommandKey = 1 << 2,
    ControlKey = 1 << 3
}
