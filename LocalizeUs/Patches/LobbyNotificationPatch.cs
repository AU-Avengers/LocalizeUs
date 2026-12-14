using HarmonyLib;

namespace LocalizeUs.Patches;

[HarmonyPatch(typeof(LobbyNotificationMessage), nameof(LobbyNotificationMessage.SetUp))]
public static class LobbyNotificationPatch
{
    public static void Postfix(LobbyNotificationMessage __instance,
        string item)
    {
        TmpAwakePatch.LoadAllFonts();
        var newText = item.Replace("<font=\"Barlow-Black SDF\" material=\"Barlow-Black Outline\">",
            $"<b>").Replace("</font>", "</b>");
        __instance.Text.text = newText;
    }
}
