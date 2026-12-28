using System.Reflection;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Fika.Documents;

// The game itself already refuses a document over the daily limit here
internal class DocumentMovePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MoveOperationDescriptor), nameof(MoveOperationDescriptor.ToInventoryOperation));
    }

    [PatchPostfix]
    public static void Postfix(IPlayer player, ref OperationCreationResult<AbstractOperation> __result)
    {
        var move = __result.Succeeded ? __result.Value.TryCast<MoveOperation>() : null;
        if (move == null || move.From.TryCast<OwnerItself>() == null || move.Item.TryCast<BattlePassItem>() == null)
        {
            return;
        }

        if (!DocumentSync.IsInChosenPass(player.ProfileId, move.Item))
        {
            __result = new StringError("Battle pass document does not belong to the selected battle pass.");
        }
    }
}
