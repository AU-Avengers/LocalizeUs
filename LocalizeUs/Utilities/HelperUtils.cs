
using System.Text.RegularExpressions;

namespace LocalizeUs.Utilities;

public static class HelperUtils
{
    /// <summary>
    /// Gets a proper string for an enum. (with spaces).
    /// </summary>
    /// <param name="enum">The enum you would like to change.</param>
    /// <returns>A proper string for the enum.</returns>
    public static string ToDisplayString(this Enum @enum)
    {
        var regex = new Regex(@"([^\^])([A-Z][a-z$])");
        return regex.Replace(@enum.ToString(), m => $"{m.Groups[1].Value} {m.Groups[2].Value}");
    }

    public static ExtendedLangs ToCustom(SupportedLangs lang)
    {
        return (ExtendedLangs)lang;
    }

    public static SupportedLangs ToBasic(ExtendedLangs lang)
    {
        return (SupportedLangs)lang;
    }

    public static void Debug(object message)
    {
        LocalizeUsPlugin.Instance.Log.LogDebug(message);
    }

    public static void Message(object message)
    {
        LocalizeUsPlugin.Instance.Log.LogMessage(message);
    }

    public static void Info(object message)
    {
        LocalizeUsPlugin.Instance.Log.LogInfo(message);
    }

    public static void Warning(object message)
    {
        LocalizeUsPlugin.Instance.Log.LogWarning(message);
    }

    public static void Error(object message)
    {
        LocalizeUsPlugin.Instance.Log.LogError(message);
    }
}
