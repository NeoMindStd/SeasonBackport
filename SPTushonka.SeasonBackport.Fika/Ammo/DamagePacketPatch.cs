using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Networking.Packets.Player.Common.SubPackets;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.AmmoEffects;

namespace SPTushonka.SeasonBackport.Fika.Ammo;

// The sender has already reduced the damage of the packet
internal class DamagePacketPatch(Type player) : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(player, nameof(FikaPlayer.HandleDamagePacket));
    }

    [PatchPrefix]
    public static void Prefix(FikaPlayer __instance, DamagePacket packet, out AmmoDamageInfo __state)
    {
        __state = CurrentHit.Info;
        if (packet.SourceId == null || packet.ProfileId == null)
        {
            return;
        }

        var ammo = packet.SourceId.ToString();
        var shooter = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByProfileID(packet.ProfileId.ToString());
        CurrentHit.BeginHit(ammo, shooter, __instance);
        CurrentHit.BeginDamage(ammo, shooter);
    }

    [PatchFinalizer]
    public static void Finalizer(AmmoDamageInfo __state)
    {
        CurrentHit.Info = __state;
    }
}
