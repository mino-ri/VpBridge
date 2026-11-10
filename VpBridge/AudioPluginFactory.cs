namespace VpBridge;

/// <summary>
/// Provides a standard implementation of <see cref="IPluginFactory3"/>.
/// </summary>
/// <param name="factoryInfo">Information about this factory that is exposed to the host.</param>
public class AudioPluginFactory(PFactoryInfo factoryInfo) : IPluginFactory3
{
    private readonly List<PluginClassInfo> _classInfos = [];
    private readonly Dictionary<Guid, Func<IUnknown>> _classInfoMap = [];
    private readonly PFactoryInfo _pFactoryInfo = factoryInfo;

    /// <summary>
    /// Registers a class to be exposed to the host.
    /// </summary>
    /// <typeparam name="T">A class exposed to the host.</typeparam>
    public void Register<T>()
        where T : class, IUnknown, IPluginClassInfoProvider<T>
    {
        var info = T.ClassInfo;
        _classInfoMap.Add(info._pClassInfo.Cid, T.Create);
        _classInfos.Add(info);
    }

    int IPluginFactory.CountClasses() => _classInfos.Count;

    HResult IPluginFactory.CreateInstance(in Guid cid, in Guid iid, out nint obj)
    {
        if (!_classInfoMap.TryGetValue(cid, out var creator))
        {
            obj = 0;
            return HResult.InvalidArgument;
        }

        var comRef = ComRef.Retain(creator());
        obj = ComActivator.CastForNative(in iid, comRef);
        return HResult.Ok;
    }

    HResult IPluginFactory.GetFactoryInfo(out PFactoryInfo info)
    {
        info = _pFactoryInfo;
        return HResult.Ok;
    }

    HResult IPluginFactory.GetClassInfo(int index, out PClassInfo info)
    {
        if ((uint)_classInfos.Count <= (uint)index)
        {
            info = default;
            return HResult.InvalidArgument;
        }

        info = _classInfos[index].PClassInfo;
        return HResult.Ok;
    }

    HResult IPluginFactory2.GetClassInfo2(int index, out PClassInfo2 info)
    {
        if ((uint)_classInfos.Count <= (uint)index)
        {
            info = default;
            return HResult.InvalidArgument;
        }

        info = _classInfos[index]._pClassInfo;
        return HResult.Ok;
    }

    HResult IPluginFactory3.GetClassInfoUnicode(int index, out PClassInfoW info)
    {
        if ((uint)_classInfos.Count <= (uint)index)
        {
            info = default;
            return HResult.InvalidArgument;
        }

        info = _classInfos[index]._pClassInfoW;
        return HResult.Ok;
    }

    HResult IPluginFactory3.SetHostContext(IUnknown context) => HResult.Ok;
}

/// <summary>
/// Represents a type that can be registered with <see cref="AudioPluginFactory"/>.
/// </summary>
/// <typeparam name="T">The type itself that implements this interface.</typeparam>
public interface IPluginClassInfoProvider<T>
    where T : class, IUnknown, IPluginClassInfoProvider<T>
{
    /// <summary>
    /// Creates a new instance.
    /// </summary>
    /// <returns>A new instance.</returns>
    abstract static T Create();

    /// <summary>
    /// Gets <see cref="PluginClassInfo"/> of this class.
    /// </summary>
    abstract static PluginClassInfo ClassInfo { get; }
}

/// <summary>
/// Represents information about the plugin.
/// An instance is returned by
/// <see cref="IPluginFactory.GetClassInfo(int, out PClassInfo)"/>,
/// <see cref="IPluginFactory2.GetClassInfo2(int, out PClassInfo2)"/>,
/// or <see cref="IPluginFactory3.GetClassInfoUnicode(int, out PClassInfoW)"/>.
/// </summary>
public class PluginClassInfo
{
    internal PClassInfo2 _pClassInfo;
    internal PClassInfoW _pClassInfoW;

    /// <summary>
    /// Creates a new instance.
    /// </summary>
    /// <param name="classId">Unique Guid of the class.</param>
    /// <param name="category">Plugin category.</param>
    /// <param name="name">Plugin name.</param>
    public PluginClassInfo(Guid classId, PluginCategory category, string name)
    {
        Cardinality = ClassCardinality.ManyInstances;
        ClassId = classId;
        Category = category;
        Name = name;
        Vendor = "";
        Version = "";
        _pClassInfo.SetDefaultSdkVersion();
        _pClassInfoW.SetDefaultSdkVersion();
    }

    internal PClassInfo PClassInfo => _pClassInfo.ToPClassInfo();

    /// <summary>
    /// Gets the unique identifier of the class.
    /// </summary>
    public Guid ClassId
    {
        get => _pClassInfo.Cid;
        private init
        {
            _pClassInfo.Cid = value;
            _pClassInfoW.Cid = value;
        }
    }

    /// <summary>
    /// Gets the cardinality of the class. Always <see cref="ClassCardinality.ManyInstances"/>.
    /// </summary>
    public ClassCardinality Cardinality
    {
        get => _pClassInfo.Cardinality;
        private init
        {
            _pClassInfo.Cardinality = value;
            _pClassInfoW.Cardinality = value;
        }
    }

    /// <summary>
    /// Gets the class category.
    /// </summary>
    public PluginCategory Category
    {
        get;
        private init
        {
            field = value;
            _pClassInfo.Category = value;
            _pClassInfoW.Category = value;
        }
    }

    /// <summary>
    /// Gets the class name.
    /// </summary>
    public string Name
    {
        get;
        private init
        {
            field = value;
            _pClassInfo.Name = value;
            _pClassInfoW.Name = value;
        }
    }

    /// <summary>
    /// Gets or initializes the component flags.
    /// </summary>
    public ComponentFlags ClassFlags
    {
        get => _pClassInfo.ClassFlags;
        init
        {
            _pClassInfo.ClassFlags = value;
            _pClassInfoW.ClassFlags = value;
        }
    }

    /// <summary>
    /// Gets or initializes the sub categories.
    /// </summary>
    public PluginSubCategory SubCategories
    {
        get;
        init
        {
            field = value;
            _pClassInfo.SubCategories = value;
            _pClassInfoW.SubCategories = value;
        }
    }

    /// <summary>
    /// Gets or initializes the vendor name. Empty by default.
    /// </summary>
    public string Vendor
    {
        get;
        init
        {
            field = value;
            _pClassInfo.Vendor = value;
            _pClassInfoW.Vendor = value;
        }
    }

    /// <summary>
    /// Gets or initializes the version string. Empty by default.
    /// </summary>
    public string Version
    {
        get;
        init
        {
            field = value;
            _pClassInfo.Version = value;
            _pClassInfoW.Version = value;
        }
    }
}
