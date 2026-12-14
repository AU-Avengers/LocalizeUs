using HarmonyLib;

namespace LocalizeUs.Patches;

[HarmonyPatch]
internal static class LanguageChangePatch
{
    [HarmonyPatch(typeof(TranslationController), nameof(TranslationController.Initialize))]
    [HarmonyPostfix]
    public static void Initialize(TranslationController __instance)
    {
        if (TranslationController.Instance.GetInstanceID() == __instance.GetInstanceID())
            CustomLocalizationProvider.OnLanguageChanged(__instance.currentLanguage.languageID);
    }

    [HarmonyPatch(typeof(TranslationController), nameof(TranslationController.SetLanguage))]
    [HarmonyPostfix]
    public static void SetLanguage(TranslationController __instance)
    {
        CustomLocalizationProvider.OnLanguageChanged(__instance.currentLanguage.languageID);
    }
}