namespace SPTushonka.SeasonBackport.Chat;

public static class ChatFeature
{
    public static void Enable()
    {
        new AllAttachmentsPatch().Enable();
        new AnyRewardMessagePatch().Enable();
        new ProcessRewardsPatch().Enable();
        new TransferQuestItemsPatch().Enable();
    }
}
