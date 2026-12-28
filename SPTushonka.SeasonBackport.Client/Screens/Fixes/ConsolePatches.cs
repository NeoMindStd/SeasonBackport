using System;
using System.Reflection;
using System.Text;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class ConsoleLogPatch : ModulePatch
{
    private const string MissingGlyphWarning = "The character with Unicode value";
    private const char Replacement = '\uFFFD';

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ConsoleScreen), nameof(ConsoleScreen.PrintUnityLog));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ref string condition, ref string stacktrace)
    {
        if (condition != null && condition.StartsWith(MissingGlyphWarning, StringComparison.Ordinal))
        {
            return false;
        }

        condition = Sanitize(condition);
        stacktrace = Sanitize(stacktrace);
        return true;
    }

    private static string Sanitize(string text)
    {
        if (string.IsNullOrEmpty(text) || !HasUnprintable(text))
        {
            return text;
        }

        var result = new StringBuilder(text.Length);
        foreach (var letter in text)
        {
            if (letter != '\r')
            {
                result.Append(IsInFont(letter) ? letter : '?');
            }
        }

        return result.ToString();
    }

    private static bool HasUnprintable(string text)
    {
        foreach (var letter in text)
        {
            if (letter == Replacement || (char.IsControl(letter) && letter is not ('\n' or '\t' or '\r')))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsInFont(char letter)
    {
        return letter is '\n' or '\t' or (>= ' ' and <= '~') or (>= '\u0400' and <= '\u04FF');
    }
}

public class ConsoleRefreshPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ConsoleScreen), nameof(ConsoleScreen.RefreshParams));
    }

    [PatchFinalizer]
    public static Exception PatchFinalizer(ConsoleScreen __instance, Exception __exception)
    {
        if (__exception != null)
        {
            __instance._logsPanel.text = $"[console render error: {GetName(__exception.Message)}]";
            __instance._consoleSlider.maxValue = __instance._logCount;
        }

        return null;
    }

    // The message of a game exception starts with the name of its class
    private static string GetName(string message)
    {
        var end = message.IndexOf(':');
        return end < 0 ? message : message[..end];
    }
}
