using System.Globalization;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using RTLTMPro;

namespace LocalizeUs;

[BepInAutoPlugin("auavengers.localize.us", "Localize Us!")]
[BepInDependency(ModLoading.ReactorID, BepInDependency.DependencyFlags.SoftDependency)]
public sealed partial class LocalizeUsPlugin : BasePlugin
{
    /// <summary>
    ///     Gets the specified Culture for string manipulations.
    /// </summary>
    public static CultureInfo Culture { get; internal set; } = new("en-US");

    public static LocalizeUsPlugin Instance { get; private set; } = null!;

    public LocalizeUsPlugin()
    {
        Instance = this;
        CustomLocale.Initialize();
    }

    public Harmony Harmony { get; } = new(Id);
    public static ConfigEntry<bool> LoadRightToLeftLanguages { get; private set; }
    public static ConfigEntry<bool> CreateBaseXmlFiles { get; private set; }

    internal static readonly LanguagePack[] Languages =
    [
        new(ExtendedLangs.Polish, 10000, "Polish", "Polski", false, "dd-MM-yyyy"),
        new(ExtendedLangs.Turkish, 10001, "Turkish", "Türkçe", false, "dd.MM.yyyy"),
        new(ExtendedLangs.Swedish, 10002, "Swedish", "Svenska", false, "yyyy-MM-dd"),
        new(ExtendedLangs.Lithuanian, 10003, "Lithuanian", "Lietuvių", false, "yyyy-MM-dd"),
        new(ExtendedLangs.Czech, 10004, "Czech", "Čeština", false, "dd. MM. yyyy"),
        new(ExtendedLangs.LiteraryChinese, 10005, "Literary Chinese", "文言文", false, "yyyy-MM-dd"),
        new(ExtendedLangs.Greek, 10006, "Greek", "ελληνικά", false, "dd-MM-yyyy"),
        new(ExtendedLangs.Arabic, 10007, "Arabic", "العربية", true, "dd-MM-yyyy"),
        new(ExtendedLangs.Hebrew, 10008, "Hebrew", "עִבְרִית", true, "dd-MM-yyyy"),
    ];

    public static LanguagePack[] GetValidLanguages()
    {
        return Languages.Where(x => !x.RightToLeft || LoadRightToLeftLanguages.Value).ToArray();
    }

    public override void Load()
    {
        LoadRightToLeftLanguages = Config.Bind("Testing", "LoadRightToLeftLanguages", false,
            "If enabled, languages like Arabic or Hebrew will be loaded in.");
        CreateBaseXmlFiles = Config.Bind("Testing", "CreateBaseXmlFiles", false,
            "If enabled, as languages are loaded, their XML files will be created.");
        var langNames = new Dictionary<string, object>();
        var supportedLangs = new Dictionary<string, object>();
        foreach (var pack in GetValidLanguages())
        {
            langNames.Add("Lang" + pack.LanguageName.Replace(" ", string.Empty), pack.StringNameId);
            supportedLangs.Add(pack.LanguageName.Replace(" ", string.Empty), (int)pack.LangEnum);
        }

        EnumInjector.InjectEnumValues<StringNames>(langNames);
        EnumInjector.InjectEnumValues<SupportedLangs>(supportedLangs);
        ModLoading.Initialize();
        ClassInjector.RegisterTypeInIl2Cpp<RTLTextMeshPro>();
        ClassInjector.RegisterTypeInIl2Cpp<RTLTextMeshPro3D>();

        Harmony.PatchAll();
    }
}

public sealed record LanguagePack(ExtendedLangs LangEnum, int StringNameId, string EnglishTitle, string LanguageName, bool RightToLeft, string DateFormat);
