using System.Collections.Generic;
using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using LoadProcess = EFT.Player.PlayerInventoryController.LoadMagazineProcess;

namespace SPTushonka.SeasonBackport.MagazineLoading;

public class LoadStartCountPatch : ModulePatch
{
    private static readonly Dictionary<string, int> StartCounts = [];

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LoadProcess), nameof(LoadProcess.RaiseLoadEventArgs));
    }

    [PatchPrefix]
    public static void PatchPrefix(LoadProcess __instance, CommandStatus __0)
    {
        var magazine = __instance._magazine;
        if (__0 == CommandStatus.Begin)
        {
            StartCounts[magazine.Id] = magazine.Count;
        }
        else
        {
            StartCounts.Remove(magazine.Id);
        }
    }

    internal static int GetLoaded(Magazine magazine)
    {
        return StartCounts.TryGetValue(magazine.Id, out var start) ? magazine.Count - start : 0;
    }
}
