using System.ComponentModel;


namespace VpBridge;

partial struct PClassInfo2
{
    /// <summary>
    /// Gets or sets the class category.
    /// </summary>
    /// <exception cref="InvalidOperationException">The getter is called when the stored category string is unknown.</exception>
    /// <exception cref="InvalidEnumArgumentException">The setter is called with an undefined value.</exception>
    public PluginCategory Category
    {
        readonly get => _category.ToPluginCategory();
        set => _category = value.ToByte32();
    }

    /// <summary>
    /// Gets or sets the sub categories.
    /// </summary>
    /// <exception cref="InvalidOperationException">The getter is called when the stored sub category string is unknown.</exception>
    /// <exception cref="InvalidEnumArgumentException">The setter is called with an undefined value.</exception>
    public PluginSubCategory SubCategories
    {
        readonly get => _subCategories.ToPluginSubCategory();
        set => _subCategories = value.ToByte128();
    }

    /// <summary>
    /// Sets the SDK version string to the version this library is based on.
    /// </summary>
    public void SetDefaultSdkVersion()
    {
        _sdkVersion = PluginClassInfoUtilities.SdkVersionByte64;
    }

    /// <summary>
    /// Converts to a <see cref="PClassInfo"/> by copying the common fields.
    /// </summary>
    /// <returns>A new <see cref="PClassInfo"/>.</returns>
    public PClassInfo ToPClassInfo()
    {
        return new()
        {
            Cid = Cid,
            Cardinality = Cardinality,
            _name = _name,
            _category = _category,
        };
    }
}

partial struct PClassInfoW
{
    /// <summary>
    /// Gets or sets the class category.
    /// </summary>
    /// <exception cref="InvalidOperationException">The getter is called when the stored category string is unknown.</exception>
    /// <exception cref="InvalidEnumArgumentException">The setter is called with an undefined value.</exception>
    public PluginCategory Category
    {
        readonly get => _category.ToPluginCategory();
        set => _category = value.ToByte32();
    }

    /// <summary>
    /// Gets or sets the sub categories.
    /// </summary>
    /// <exception cref="InvalidOperationException">The getter is called when the stored sub category string is unknown.</exception>
    /// <exception cref="InvalidEnumArgumentException">The setter is called with an undefined value.</exception>
    public PluginSubCategory SubCategories
    {
        readonly get => _subCategories.ToPluginSubCategory();
        set => _subCategories = value.ToByte128();
    }

    /// <summary>
    /// Sets the SDK version string to the version this library is based on.
    /// </summary>
    public void SetDefaultSdkVersion()
    {
        _sdkVersion = PluginClassInfoUtilities.SdkVersionString64;
    }
}

/// <summary>
/// Specifies the category of a class exposed by a plugin factory.
/// </summary>
public enum PluginCategory
{
    /// <summary>
    /// No category (empty string).
    /// </summary>
    None,
    /// <summary>
    /// Audio processor component (<c>"Audio Module Class"</c>).
    /// </summary>
    Processor,
    /// <summary>
    /// Edit controller component (<c>"Component Controller Class"</c>).
    /// </summary>
    Controller,
    /// <summary>
    /// Test class (<c>"Test Class"</c>).
    /// </summary>
    TestProvider,
}

/// <summary>
/// Specifies the sub categories of a plugin.
/// </summary>
public enum PluginSubCategory
{
    /// <summary>
    /// No sub category (empty string).
    /// </summary>
    None,
    /// <summary>
    /// <c>"Fx"</c>
    /// </summary>
    Fx,
    /// <summary>
    /// <c>"Fx|Analyzer"</c>
    /// </summary>
    FxAnalyzer,
    /// <summary>
    /// <c>"Fx|Bass"</c>
    /// </summary>
    FxBass,
    /// <summary>
    /// <c>"Fx|Channel Strip"</c>
    /// </summary>
    FxChannelStrip,
    /// <summary>
    /// <c>"Fx|Delay"</c>
    /// </summary>
    FxDelay,
    /// <summary>
    /// <c>"Fx|Distortion"</c>
    /// </summary>
    FxDistortion,
    /// <summary>
    /// <c>"Fx|Drums"</c>
    /// </summary>
    FxDrums,
    /// <summary>
    /// <c>"Fx|Dynamics"</c>
    /// </summary>
    FxDynamics,
    /// <summary>
    /// <c>"Fx|EQ"</c>
    /// </summary>
    FxEQ,
    /// <summary>
    /// <c>"Fx|Filter"</c>
    /// </summary>
    FxFilter,
    /// <summary>
    /// <c>"Fx|Generator"</c>
    /// </summary>
    FxGenerator,
    /// <summary>
    /// <c>"Fx|Guitar"</c>
    /// </summary>
    FxGuitar,
    /// <summary>
    /// <c>"Fx|Instrument"</c>
    /// </summary>
    FxInstrument,
    /// <summary>
    /// <c>"Fx|Instrument|External"</c>
    /// </summary>
    FxInstrumentExternal,
    /// <summary>
    /// <c>"Fx|Mastering"</c>
    /// </summary>
    FxMastering,
    /// <summary>
    /// <c>"Fx|Microphone"</c>
    /// </summary>
    FxMicrophone,
    /// <summary>
    /// <c>"Fx|Modulation"</c>
    /// </summary>
    FxModulation,
    /// <summary>
    /// <c>"Fx|Network"</c>
    /// </summary>
    FxNetwork,
    /// <summary>
    /// <c>"Fx|Pitch Shift"</c>
    /// </summary>
    FxPitchShift,
    /// <summary>
    /// <c>"Fx|Restoration"</c>
    /// </summary>
    FxRestoration,
    /// <summary>
    /// <c>"Fx|Reverb"</c>
    /// </summary>
    FxReverb,
    /// <summary>
    /// <c>"Fx|Spatial"</c>
    /// </summary>
    FxSpatial,
    /// <summary>
    /// <c>"Fx|Surround"</c>
    /// </summary>
    FxSurround,
    /// <summary>
    /// <c>"Fx|Tools"</c>
    /// </summary>
    FxTools,
    /// <summary>
    /// <c>"Fx|Vocals"</c>
    /// </summary>
    FxVocals,
    /// <summary>
    /// <c>"Instrument"</c>
    /// </summary>
    Instrument,
    /// <summary>
    /// <c>"Instrument|Drum"</c>
    /// </summary>
    InstrumentDrum,
    /// <summary>
    /// <c>"Instrument|External"</c>
    /// </summary>
    InstrumentExternal,
    /// <summary>
    /// <c>"Instrument|Piano"</c>
    /// </summary>
    InstrumentPiano,
    /// <summary>
    /// <c>"Instrument|Sampler"</c>
    /// </summary>
    InstrumentSampler,
    /// <summary>
    /// <c>"Instrument|Synth"</c>
    /// </summary>
    InstrumentSynth,
    /// <summary>
    /// <c>"Instrument|Synth|Sampler"</c>
    /// </summary>
    InstrumentSynthSampler,
}

internal static class PluginClassInfoUtilities
{
    public static readonly Byte64 SdkVersionByte64 = "VST 3.8.1";
    public static readonly String64 SdkVersionString64 = "VST 3.8.1";

    private static readonly Byte32 Processor = "Audio Module Class";
    private static readonly Byte32 Controller = "Component Controller Class";
    private static readonly Byte32 TestProvider = "Test Class";

    private static readonly Byte128 Fx = "Fx";
    private static readonly Byte128 FxAnalyzer = "Fx|Analyzer";
    private static readonly Byte128 FxBass = "Fx|Bass";
    private static readonly Byte128 FxChannelStrip = "Fx|Channel Strip";
    private static readonly Byte128 FxDelay = "Fx|Delay";
    private static readonly Byte128 FxDistortion = "Fx|Distortion";
    private static readonly Byte128 FxDrums = "Fx|Drums";
    private static readonly Byte128 FxDynamics = "Fx|Dynamics";
    private static readonly Byte128 FxEQ = "Fx|EQ";
    private static readonly Byte128 FxFilter = "Fx|Filter";
    private static readonly Byte128 FxGenerator = "Fx|Generator";
    private static readonly Byte128 FxGuitar = "Fx|Guitar";
    private static readonly Byte128 FxInstrument = "Fx|Instrument";
    private static readonly Byte128 FxInstrumentExternal = "Fx|Instrument|External";
    private static readonly Byte128 FxMastering = "Fx|Mastering";
    private static readonly Byte128 FxMicrophone = "Fx|Microphone";
    private static readonly Byte128 FxModulation = "Fx|Modulation";
    private static readonly Byte128 FxNetwork = "Fx|Network";
    private static readonly Byte128 FxPitchShift = "Fx|Pitch Shift";
    private static readonly Byte128 FxRestoration = "Fx|Restoration";
    private static readonly Byte128 FxReverb = "Fx|Reverb";
    private static readonly Byte128 FxSpatial = "Fx|Spatial";
    private static readonly Byte128 FxSurround = "Fx|Surround";
    private static readonly Byte128 FxTools = "Fx|Tools";
    private static readonly Byte128 FxVocals = "Fx|Vocals";
    private static readonly Byte128 Instrument = "Instrument";
    private static readonly Byte128 InstrumentDrum = "Instrument|Drum";
    private static readonly Byte128 InstrumentExternal = "Instrument|External";
    private static readonly Byte128 InstrumentPiano = "Instrument|Piano";
    private static readonly Byte128 InstrumentSampler = "Instrument|Sampler";
    private static readonly Byte128 InstrumentSynth = "Instrument|Synth";
    private static readonly Byte128 InstrumentSynthSampler = "Instrument|Synth|Sampler";

    private static readonly Dictionary<Byte32, PluginCategory> PluginCategoryMap = new()
    {
        [default] = default,
        [Processor] = PluginCategory.Processor,
        [Controller] = PluginCategory.Controller,
        [TestProvider] = PluginCategory.TestProvider,
    };

    private static readonly Dictionary<Byte128, PluginSubCategory> PluginSubCategoryMap = new()
    {
        [default] = default,
        [Fx] = PluginSubCategory.Fx,
        [FxAnalyzer] = PluginSubCategory.FxAnalyzer,
        [FxBass] = PluginSubCategory.FxBass,
        [FxChannelStrip] = PluginSubCategory.FxChannelStrip,
        [FxDelay] = PluginSubCategory.FxDelay,
        [FxDistortion] = PluginSubCategory.FxDistortion,
        [FxDrums] = PluginSubCategory.FxDrums,
        [FxDynamics] = PluginSubCategory.FxDynamics,
        [FxEQ] = PluginSubCategory.FxEQ,
        [FxFilter] = PluginSubCategory.FxFilter,
        [FxGenerator] = PluginSubCategory.FxGenerator,
        [FxGuitar] = PluginSubCategory.FxGuitar,
        [FxInstrument] = PluginSubCategory.FxInstrument,
        [FxInstrumentExternal] = PluginSubCategory.FxInstrumentExternal,
        [FxMastering] = PluginSubCategory.FxMastering,
        [FxMicrophone] = PluginSubCategory.FxMicrophone,
        [FxModulation] = PluginSubCategory.FxModulation,
        [FxNetwork] = PluginSubCategory.FxNetwork,
        [FxPitchShift] = PluginSubCategory.FxPitchShift,
        [FxRestoration] = PluginSubCategory.FxRestoration,
        [FxReverb] = PluginSubCategory.FxReverb,
        [FxSpatial] = PluginSubCategory.FxSpatial,
        [FxSurround] = PluginSubCategory.FxSurround,
        [FxTools] = PluginSubCategory.FxTools,
        [FxVocals] = PluginSubCategory.FxVocals,
        [Instrument] = PluginSubCategory.Instrument,
        [InstrumentDrum] = PluginSubCategory.InstrumentDrum,
        [InstrumentExternal] = PluginSubCategory.InstrumentExternal,
        [InstrumentPiano] = PluginSubCategory.InstrumentPiano,
        [InstrumentSampler] = PluginSubCategory.InstrumentSampler,
        [InstrumentSynth] = PluginSubCategory.InstrumentSynth,
        [InstrumentSynthSampler] = PluginSubCategory.InstrumentSynthSampler,
    };

    public static PluginCategory ToPluginCategory(this in Byte32 byte32)
    {
        return PluginCategoryMap.TryGetValue(byte32, out var result)
            ? result
            : throw new InvalidOperationException("Invalid PluginCategory.");
    }

    public static PluginSubCategory ToPluginSubCategory(this in Byte128 byte128)
    {
        return PluginSubCategoryMap.TryGetValue(byte128, out var result)
            ? result
            : throw new InvalidOperationException("Invalid PluginSubCategory.");
    }

    public static Byte32 ToByte32(this PluginCategory pluginCategory)
    {
        return pluginCategory switch
        {
            PluginCategory.None => default,
            PluginCategory.Processor => Processor,
            PluginCategory.Controller => Controller,
            PluginCategory.TestProvider => TestProvider,
            _ => throw new InvalidEnumArgumentException()
        };
    }

    public static Byte128 ToByte128(this PluginSubCategory pluginSubCategory)
    {
        return pluginSubCategory switch
        {
            PluginSubCategory.None => default,
            PluginSubCategory.Fx => Fx,
            PluginSubCategory.FxAnalyzer => FxAnalyzer,
            PluginSubCategory.FxBass => FxBass,
            PluginSubCategory.FxChannelStrip => FxChannelStrip,
            PluginSubCategory.FxDelay => FxDelay,
            PluginSubCategory.FxDistortion => FxDistortion,
            PluginSubCategory.FxDrums => FxDrums,
            PluginSubCategory.FxDynamics => FxDynamics,
            PluginSubCategory.FxEQ => FxEQ,
            PluginSubCategory.FxFilter => FxFilter,
            PluginSubCategory.FxGenerator => FxGenerator,
            PluginSubCategory.FxGuitar => FxGuitar,
            PluginSubCategory.FxInstrument => FxInstrument,
            PluginSubCategory.FxInstrumentExternal => FxInstrumentExternal,
            PluginSubCategory.FxMastering => FxMastering,
            PluginSubCategory.FxMicrophone => FxMicrophone,
            PluginSubCategory.FxModulation => FxModulation,
            PluginSubCategory.FxNetwork => FxNetwork,
            PluginSubCategory.FxPitchShift => FxPitchShift,
            PluginSubCategory.FxRestoration => FxRestoration,
            PluginSubCategory.FxReverb => FxReverb,
            PluginSubCategory.FxSpatial => FxSpatial,
            PluginSubCategory.FxSurround => FxSurround,
            PluginSubCategory.FxTools => FxTools,
            PluginSubCategory.FxVocals => FxVocals,
            PluginSubCategory.Instrument => Instrument,
            PluginSubCategory.InstrumentDrum => InstrumentDrum,
            PluginSubCategory.InstrumentExternal => InstrumentExternal,
            PluginSubCategory.InstrumentPiano => InstrumentPiano,
            PluginSubCategory.InstrumentSampler => InstrumentSampler,
            PluginSubCategory.InstrumentSynth => InstrumentSynth,
            PluginSubCategory.InstrumentSynthSampler => InstrumentSynthSampler,
            _ => throw new InvalidEnumArgumentException(),
        };
    }
}
