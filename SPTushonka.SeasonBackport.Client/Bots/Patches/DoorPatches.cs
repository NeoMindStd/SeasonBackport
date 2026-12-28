using System.Reflection;
using EFT;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Bots.Doors;

namespace SPTushonka.SeasonBackport.Bots.Patches;

public class DoorLinkPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(NavMeshDoorLink), nameof(NavMeshDoorLink.SetDoor));
    }

    [PatchPrefix]
    public static void PatchPrefix(NavMeshDoorLink __instance)
    {
        if (CarvingDoors.Contains(__instance))
        {
            __instance.ShallTryInteract = true;
        }
    }

    [PatchPostfix]
    public static void PatchPostfix(NavMeshDoorLink __instance, Door door)
    {
        DoorLinks.Add(__instance, door);
    }
}

public class DoorCarvePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotDoorsController), nameof(BotDoorsController.InitCarveStates));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        foreach (var link in DoorLinks.All)
        {
            link.InitCarveState();
        }
    }
}

public class DoorUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotDoorOpener), nameof(BotDoorOpener.ManualUpdate));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotDoorOpener __instance, bool __runOriginal)
    {
        if (__runOriginal)
        {
            DoorOpenerState.Get(__instance).ManualUpdate();
        }

        return false;
    }
}

public class DoorStatusPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotDoorOpener), nameof(BotDoorOpener.UpdateDoorInteractionStatus));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotDoorOpener __instance, bool __runOriginal, ref DoorInteractionStatus __result)
    {
        if (__runOriginal)
        {
            __result = DoorOpenerState.Get(__instance).UpdateDoorInteractionStatus();
        }

        return false;
    }
}

public class DoorSearchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotDoorOpener), nameof(BotDoorOpener.FindCurrentDoorLinks));
    }

    [PatchPrefix]
    public static bool PatchPrefix(
        BotDoorOpener __instance,
        bool __runOriginal,
        ref Il2CppSystem.Collections.Generic.List<NavMeshDoorLink> __result
    )
    {
        if (__runOriginal)
        {
            __result = DoorOpenerState.Get(__instance).FindCurrentDoorLinks();
        }

        return false;
    }
}

public class DoorInteractPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotDoorOpener), nameof(BotDoorOpener.Interact));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotDoorOpener __instance, bool __runOriginal, Door door, EInteractionType Etype)
    {
        if (__runOriginal)
        {
            DoorOpenerState.Get(__instance).Interact(door, Etype);
        }

        return false;
    }
}

public class DoorBotRemovePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotOwner), nameof(BotOwner.Dispose));
    }

    [PatchPostfix]
    public static void PatchPostfix(BotOwner __instance)
    {
        if (__instance.DoorOpener != null)
        {
            DoorOpenerState.Remove(__instance.DoorOpener);
        }
    }
}
