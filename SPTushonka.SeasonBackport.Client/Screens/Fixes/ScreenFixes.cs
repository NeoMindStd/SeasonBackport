using Il2CppInterop.Runtime.Injection;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

internal static class ScreenFixes
{
    public static void Enable()
    {
        new CultistCirclePatch().Enable();
        new ImpostorQualityPatch().Enable();
        new TagFieldPatch().Enable();
        new EquipmentSearchFieldPatch().Enable();
        new EquipmentSearchPatch().Enable();
        new NoteFieldPatch().Enable();
        new NoteCaretPatch().Enable();
        new ProfilePictureHeaderPatch().Enable();
        new ResamplingLabelPatch().Enable();
        new GroupPreviewShowPatch().Enable();
        new GroupPreviewUpdatePatch().Enable();
        new GroupPreviewClosePatch().Enable();
        new ScavSideSwitchPatch().Enable();
        new ScavSideNextPatch().Enable();
        new EffectListPatch().Enable();
        new AfterEffectPatch().Enable();
        new AppearancePreviewPatch().Enable();
        new DisplayMessagePatch().Enable();
        new SelectDialoguePatch().Enable();
        new ShowDialoguePatch().Enable();
        new SendReadQueuePatch().Enable();
        new ReadAnswerPatch().Enable();
        new ConsoleLogPatch().Enable();
        new ConsoleRefreshPatch().Enable();
        ClassInjector.RegisterTypeInIl2Cpp<PixelSnapper>();
        new FrameAwakePatch().Enable();
        new FrameScalePatch().Enable();
    }
}
