using System;
using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineLoading;

public class LoadRingPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.SetLoadMagazineStatus));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemView __instance, LoadMagazineEventArgs __0)
    {
        var magazine = __0.Status == CommandStatus.Begin ? __0.TargetItem?.TryCast<Magazine>() : null;
        if (magazine == null)
        {
            return true;
        }

        var done = Math.Clamp(LoadStartCountPatch.GetLoaded(magazine), 0, __0.LoadCount);
        __instance.IsBeingLoadedMagazine.Value = true;
        __instance.Animator.StartLoading(__0.LoadTime, __0.LoadCount - done, done);
        return false;
    }
}

public class UnloadRingPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.SetUnloadMagazineStatus));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemView __instance, UnloadMagazineEventArgs __0)
    {
        if (__0.Status != CommandStatus.Begin)
        {
            return true;
        }

        var total = __0.UnloadCount + __0.StartCount;
        var left = Math.Clamp(__0.FromItem.Count, 0, total);
        __instance.IsBeingUnloadedMagazine.Value = true;
        __instance.Animator.StartLoading(__0.UnloadTime, left, total - left);
        return false;
    }
}
