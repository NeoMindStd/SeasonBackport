using System.Reflection;
using ChatShared;
using Comfort.Common;
using EFT;
using EFT.UI.Chat;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;
using Messages = Il2CppSystem.Collections.Generic.List<ChatShared.DialogueChatMessage>;
using Task = Il2CppSystem.Threading.Tasks.Task;

namespace SPTushonka.SeasonBackport.Chat;

public class AllAttachmentsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(SocialNetwork.__c__DisplayClass166_0),
            nameof(SocialNetwork.__c__DisplayClass166_0._AllAttachmentsFromDialog_b__0)
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(SocialNetwork.__c__DisplayClass166_0 __instance, Result<ChatMessagesList> __0)
    {
        if (!__instance.__4__this.TryGetDialog(__instance.dialogId, out var dialogue))
        {
            return;
        }

        DialogueRewards.Answered = dialogue;
        if (__0.Succeed)
        {
            DialogueRewards.SetAllRewardMessages(dialogue, __0.Value.messages);
        }
    }

    [PatchFinalizer]
    public static void PatchFinalizer()
    {
        DialogueRewards.Answered = null;
    }
}

public class AnyRewardMessagePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.PropertyGetter(typeof(UpdatableChatDialogue), nameof(UpdatableChatDialogue.AnyRewardMessage));
    }

    [PatchPrefix]
    public static bool PatchPrefix(UpdatableChatDialogue __instance, ref bool __result)
    {
        __result = DialogueRewards.HasRewards(__instance);
        return false;
    }
}

public class ProcessRewardsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ChatScreen), nameof(ChatScreen.ProcessRewards));
    }

    [PatchPrefix]
    public static void PatchPrefix(ChatScreen __instance, Il2CppReferenceArray<DialogueChatMessage> __0)
    {
        DialogueRewards.SetOwner(__0, DialogueRewards.Answered ?? __instance._social.SelectedDialogue);
    }

    [PatchPostfix]
    public static void PatchPostfix(Il2CppReferenceArray<DialogueChatMessage> __0, Task __result)
    {
        if (__0 != null && __0.Length > 0)
        {
            _ = DialogueRewards.Finish(__0, __result.AsManaged());
        }
    }
}

public class TransferQuestItemsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ChatScreen), nameof(ChatScreen.TransferAllQuestItems));
    }

    [PatchPostfix]
    public static void PatchPostfix(Messages __0, Task __result)
    {
        _ = DialogueRewards.TransferQuestItems(__0[0], __result.AsManaged());
    }
}
