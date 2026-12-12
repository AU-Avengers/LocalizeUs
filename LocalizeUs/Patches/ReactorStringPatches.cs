using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace LocalizeUs.Patches;

[HarmonyPatch]
internal static class ReactorStringPatches
{
    [HarmonyPriority(Priority.Last)]
    [HarmonyPatch(typeof(TranslationController), nameof(TranslationController.GetString), typeof(StringNames), typeof(Il2CppReferenceArray<Il2CppSystem.Object>))]
    [HarmonyPatch(typeof(TranslationController), nameof(TranslationController.GetStringWithDefault), typeof(StringNames), typeof(string), typeof(Il2CppReferenceArray<Il2CppSystem.Object>))]
    [HarmonyPrefix]
    public static bool StringNamesPatch(StringNames id, Il2CppReferenceArray<Il2CppSystem.Object> parts, out string __result)
    {
        if (CustomLocalizationProvider.TryGetTextFormatted(id, parts, out __result))
        {
            return false;
        }

        return true;
    }

    [HarmonyPriority(Priority.Last)]
    [HarmonyPatch(typeof(TranslationController), nameof(TranslationController.GetString), typeof(string), typeof(string), typeof(Il2CppReferenceArray<Il2CppSystem.Object>))]
    [HarmonyPrefix]
    public static bool SystemTypesStringPatch(
        TranslationController __instance,
        string id,
        Il2CppReferenceArray<Il2CppSystem.Object> parts,
        ref string __result)
    {
        if (!int.TryParse(id, out var intId))
        {
            return true;
        }

        var stringName = (StringNames) intId;
        return !CustomLocalizationProvider.TryGetTextFormatted(stringName, parts, out __result);
    }

    /*
    [HarmonyPatch(typeof(TranslationController), nameof(TranslationController.GetString), typeof(SystemTypes))]
    [HarmonyPrefix]
    public static bool SystemTypesStringPatch(TranslationController __instance, SystemTypes room, ref string __result)
    {
        if (CustomLocalizationProvider.TryGetStringName(room, out var stringName))
        {
            if (CustomLocalizationProvider.TryGetText(stringName, out var text))
            {
                __result = text;
                return false;
            }

            __result = __instance.GetString(stringName);
            return false;
        }

        return true;
    }

    [HarmonyPatch(typeof(TranslationController), nameof(TranslationController.GetSystemName))]
    [HarmonyPrefix]
    public static bool SystemTypesStringNamesPatch(SystemTypes room, ref StringNames __result)
    {
        if (CustomLocalizationProvider.TryGetStringName(room, out var stringName))
        {
            __result = stringName;
            return false;
        }

        return true;
    }

    [HarmonyPatch(typeof(TranslationController), nameof(TranslationController.GetString), typeof(TaskTypes))]
    [HarmonyPrefix]
    public static bool TaskTypesStringPatch(TranslationController __instance, TaskTypes task, ref string __result)
    {
        if (CustomLocalizationProvider.TryGetStringName(task, out var stringName))
        {
            if (CustomLocalizationProvider.TryGetText(stringName, out var text))
            {
                __result = text;
                return false;
            }

            __result = __instance.GetString(stringName);
            return false;
        }

        return true;
    }

    [HarmonyPatch(typeof(TranslationController), nameof(TranslationController.GetTaskName))]
    [HarmonyPrefix]
    public static bool TaskTypesStringNamesPatch(TaskTypes task, ref StringNames __result)
    {
        if (CustomLocalizationProvider.TryGetStringName(task, out var stringName))
        {
            __result = stringName;
            return false;
        }

        return true;
    }*/
}