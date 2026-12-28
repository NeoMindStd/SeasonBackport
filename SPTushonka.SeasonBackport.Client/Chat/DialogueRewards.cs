using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ChatShared;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace SPTushonka.SeasonBackport.Chat;

internal static class DialogueRewards
{
    private static readonly Dictionary<IntPtr, LoadedRewards> Loaded = [];
    private static readonly Dictionary<string, UpdatableChatDialogue> Owners = [];

    public static UpdatableChatDialogue Answered { get; set; }

    public static void SetAllRewardMessages(UpdatableChatDialogue dialogue, Il2CppReferenceArray<DialogueChatMessage> messages)
    {
        Loaded[dialogue.Pointer] = new LoadedRewards(dialogue, messages ?? new Il2CppReferenceArray<DialogueChatMessage>(0));
        dialogue.OnDialogueAttachmentsChanged.Invoke();
    }

    public static bool HasRewards(UpdatableChatDialogue dialogue)
    {
        var messages = dialogue.ChatMessages;
        for (var i = 0; i < messages.Count; i++)
        {
            if (messages[i].DisplayRewardStatus)
            {
                return true;
            }
        }

        return HasUnloadedRewards(dialogue);
    }

    public static void SetOwner(Il2CppReferenceArray<DialogueChatMessage> messages, UpdatableChatDialogue dialogue)
    {
        if (messages == null)
        {
            return;
        }

        foreach (var message in messages)
        {
            Owners[message._id] = dialogue;
        }
    }

    public static async Task Finish(Il2CppReferenceArray<DialogueChatMessage> messages, Task rewards)
    {
        await rewards;
        var dialogue = Owners[messages[0]._id];
        foreach (var message in messages)
        {
            Owners.Remove(message._id);
        }

        dialogue.OnDialogueAttachmentsChanged.Invoke();
    }

    public static async Task TransferQuestItems(DialogueChatMessage message, Task transfer)
    {
        var dialogue = Owners[message._id];
        await transfer;
        dialogue.OnDialogueAttachmentsChanged.Invoke();
    }

    private static bool HasUnloadedRewards(UpdatableChatDialogue dialogue)
    {
        if (!Loaded.TryGetValue(dialogue.Pointer, out var loaded))
        {
            return dialogue.HasMessagesWithRewards && !dialogue.FullyRead;
        }

        foreach (var message in loaded.Messages)
        {
            if (message.DisplayRewardStatus)
            {
                return true;
            }
        }

        return false;
    }

    private sealed record LoadedRewards(UpdatableChatDialogue Dialogue, Il2CppReferenceArray<DialogueChatMessage> Messages);
}
