using System.Globalization;
using System.Text;
using AmongUs.GameOptions;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace LocalizeUs.Localization;

public static class CustomLocalizationProvider
{
    private static bool _loadedStrings;
    public static SupportedLangs? CurrentLanguage { get; private set; }
    public static bool UseRightToLeft { get; private set; }
    public static void Register()
    {
        if (TranslationController.InstanceExists)
        {
            var lang = TranslationController.Instance.currentLanguage.languageID;
            OnLanguageChanged(lang);
            CurrentLanguage = lang;
        }
    }

    public static bool TryGetText(StringNames stringName, out string? result)
    {
        if ((int)stringName >= 0)
        {
            var localeText = CustomLocale.GetParsed(stringName.ToString());
            if (!localeText.Contains("STRMISS"))
            {
                result = localeText;
                return true;
            }
        }
        result = null;
        return false;
    }

    public static bool TryGetTextFormatted(StringNames stringName, Il2CppReferenceArray<Il2CppSystem.Object> parts, out string? result)
    {
        if (!TryGetText(stringName, out result)) return false;

        result = Il2CppSystem.String.Format(result, parts);
        return true;
    }

    public static void OnLanguageChanged(SupportedLangs newLanguage)
    {
        var langPack = LocalizeUsPlugin.Languages.FirstOrDefault(x => x.LangEnum == (ExtendedLangs)newLanguage);
        UseRightToLeft = langPack != null && langPack.RightToLeft;
        if (!_loadedStrings)
        {
            CustomLocale.LoadExternalLocale();
            _loadedStrings = true;
        }

        if (CustomLocale.LangCultureList.TryGetValue(ToCustom(newLanguage), out var culture))
        {
            LocalizeUsPlugin.Culture = new(culture);
        }

        if (LocalizeUsPlugin.CreateBaseXmlFiles.Value)
        {
            var sBuilder = new StringBuilder();
            sBuilder.AppendLine($"<?xml version='1.0' encoding='UTF-8'?>");
            sBuilder.AppendLine($"<resources>");
            foreach (var stringName in TranslationController.Instance.currentLanguage.AllStrings)
            {
                var value = stringName.Value.Replace("<", "{").Replace(">", "}").Replace("&", "{and}");
                if (newLanguage == SupportedLangs.English)
                {
                    if (stringName.Key.StartsWith("Cosmetic.", StringComparison.InvariantCultureIgnoreCase))
                    {
                        sBuilder.AppendLine(CultureInfo.InvariantCulture, $"<string name=\"{stringName.Key}\" weblate-flags=\"priority:25\">{value}</string>");
                    }
                    else if (stringName.Key.Contains("Role") || Enum.GetValues<RoleTypes>().Any(x => stringName.Key.Contains(x.ToString())))
                    {
                        sBuilder.AppendLine(CultureInfo.InvariantCulture, $"<string name=\"{stringName.Key}\" weblate-flags=\"priority:125\">{value}</string>");
                    }
                    else
                    {
                        sBuilder.AppendLine(CultureInfo.InvariantCulture, $"<string name=\"{stringName.Key}\">{value}</string>");
                    }
                }
                else
                {
                    sBuilder.AppendLine(CultureInfo.InvariantCulture, $"<string name=\"{stringName.Key}\">{value}</string>");
                }
            }
            sBuilder.AppendLine($"</resources>");
            Directory.CreateDirectory(Path.Combine(BepInEx.Paths.BepInExRootPath, "LuLocale"));
            File.WriteAllText(Path.Combine(BepInEx.Paths.BepInExRootPath, "LuLocale", CustomLocale.LangList[(ExtendedLangs)newLanguage]), sBuilder.ToString());
        }
    }
}