using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using TMPro;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class TagFieldPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EditTagWindow), nameof(EditTagWindow.Show), [typeof(TagComponent)]);
    }

    [PatchPostfix]
    public static void PatchPostfix(EditTagWindow __instance)
    {
        __instance._tagInput.ActivateInputField();
    }
}

public class EquipmentSearchFieldPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(EquipItemWindow),
            nameof(EquipItemWindow.Show),
            [typeof(Slot), typeof(InventoryController), typeof(IEftSession), typeof(SkillManager), typeof(Vector3)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(EquipItemWindow __instance)
    {
        __instance._inputField.ActivateInputField();
    }
}

public class NoteFieldPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(NoteWindow),
            nameof(NoteWindow.Show),
            [typeof(Il2CppSystem.Action<string>), typeof(Il2CppSystem.Action)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(NoteWindow __instance)
    {
        __instance._note.ActivateInputField();
    }
}

public class NoteCaretPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TasksScreen), nameof(TasksScreen.StartEditNote));
    }

    [PatchPostfix]
    public static void PatchPostfix(TasksScreen __instance)
    {
        TMP_InputField field = __instance._noteWindow._note;
        field.selectionStringAnchorPosition = field.text.Length;
        field.selectionStringFocusPosition = field.text.Length;
    }
}
