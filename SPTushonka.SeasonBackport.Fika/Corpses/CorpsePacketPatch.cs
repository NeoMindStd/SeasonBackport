using System.Reflection;
using EFT;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Fika.Corpses;

internal class CorpsePacketPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ObservedCorpse), nameof(ObservedCorpse.ApplyNetPacket));
    }

    [PatchPrefix]
    public static bool Prefix(ObservedCorpse __instance, CorpseSyncPacket packet, float remoteTime)
    {
        ObservedCorpseSync.ApplyNetPacket(__instance, packet, remoteTime);
        return false;
    }
}
