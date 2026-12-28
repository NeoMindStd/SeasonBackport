using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using Fika.Core.Main.Utils;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using static Fika.Core.Networking.Packets.World.RequestSubPackets;

namespace SPTushonka.SeasonBackport.Fika.Documents;

internal class HostDocumentsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassDocumentsRequest), nameof(BattlePassDocumentsRequest.SpawnSyncedForHost));
    }

    [PatchPrefix]
    public static bool Prefix(GameWorld gameWorld, Player player)
    {
        if (DocumentSync.HostTemplateIds == null)
        {
            return true;
        }

        var count = player.Profile.GetBattlePassDocumentLimitRemainingForRaid();
        foreach (var index in DocumentRoll.Select(gameWorld, DocumentSync.HostTemplateIds, count))
        {
            var lootItem = gameWorld._battlePassDocumentLootItems[index];
            gameWorld.SpawnBattlePassDocument(lootItem, lootItem.Item.CloneItem(null), player.ProfileId);
        }

        return false;
    }
}
