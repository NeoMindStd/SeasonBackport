using System.Reflection;
using ChatShared;
using EFT;
using EFT.UI.Chat;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class DisplayMessagePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(SocialNetwork),
            nameof(SocialNetwork.DisplayMessage),
            [typeof(DialogueChatMessage), typeof(UpdatableChatDialogue)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(SocialNetwork __instance, UpdatableChatDialogue dialogue)
    {
        if (__instance._chatScreenOpen && dialogue.Pointer == __instance.SelectedDialogue?.Pointer)
        {
            __instance.AddToReadQueue(dialogue);
        }
        else if (dialogue.Type != EMessageType.GlobalChat)
        {
            __instance.ReadDialoguesQueue.Remove(dialogue);
        }
    }
}

public class SelectDialoguePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SocialNetwork), nameof(SocialNetwork.SetDialogueSelected));
    }

    [PatchPrefix]
    public static void PatchPrefix(SocialNetwork __instance, UpdatableChatDialogue dialogue, bool isSelected)
    {
        if (isSelected && dialogue != null && __instance._chatScreenOpen)
        {
            __instance.AddUnreadToReadQueue(dialogue);
        }
    }
}

public class ShowDialoguePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ChatScreen), nameof(ChatScreen.OnSelectedDialogChanged));
    }

    [PatchPostfix]
    public static void PatchPostfix(ChatScreen __instance)
    {
        var social = __instance._social;
        if (social.SelectedDialogue != null)
        {
            social.AddUnreadToReadQueue(social.SelectedDialogue);
        }
    }
}

public class SendReadQueuePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SocialNetwork), nameof(SocialNetwork.ReadDialogues));
    }

    [PatchPostfix]
    public static void PatchPostfix(SocialNetwork __instance)
    {
        __instance.ReadDialoguesQueue?.Clear();
    }
}

public class ReadAnswerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(SocialNetwork.__c__DisplayClass157_0),
            nameof(SocialNetwork.__c__DisplayClass157_0._ReadDialogues_b__1)
        );
    }

    // The game empties the queue here and loses what was read since the request
    [PatchPrefix]
    public static bool PatchPrefix(SocialNetwork.__c__DisplayClass157_0 __instance)
    {
        __instance.callback?.Invoke();
        return false;
    }
}

internal static class ReadQueue
{
    public static void AddUnreadToReadQueue(this SocialNetwork social, UpdatableChatDialogue dialogue)
    {
        if (dialogue.New > 0 || dialogue.AttachmentsNew > 0)
        {
            social.AddToReadQueue(dialogue);
        }
    }

    public static void AddToReadQueue(this SocialNetwork social, UpdatableChatDialogue dialogue)
    {
        if (dialogue.Type != EMessageType.GlobalChat && !social.ReadDialoguesQueue.Contains(dialogue))
        {
            social.ReadDialoguesQueue.Add(dialogue);
        }
    }
}
