using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ItemPrefabs;

public class NoteTemplatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(ReadNoteWindow),
            nameof(ReadNoteWindow.Show),
            [typeof(NoteItem), typeof(ItemContext), typeof(ItemController)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(NoteItem noteItem)
    {
        ItemAssets.AddToCache<NoteItemModelView>("UI/NoteTemplates/", noteItem.NoteTemplatePrefab);
    }
}
