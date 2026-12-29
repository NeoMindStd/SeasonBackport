using BepInEx.Unity.IL2CPP;
using EFT;
using SPTushonka.SeasonBackport.Soldiers.Patches;

namespace SPTushonka.SeasonBackport.Soldiers;

internal static class SoldiersFeature
{
    private const string Voices = "assets/content/audio/phrases/";

    public static void Enable()
    {
        SoldierRoles.AddNames();
        IL2CPPChainloader.Instance.Finished += SoldierRoles.AddSettings;

        InGameBundles._phrasesPaths["Untar_1"] = Voices + "untar_1_voice.bundle";
        InGameBundles._phrasesPaths["Untar_2"] = Voices + "untar_2_voice.bundle";
        InGameBundles._phrasesPaths["Untar_3"] = Voices + "untar_3_voice.bundle";

        new SoldierBrainPatch().Enable();
        new SoldierBossLogicPatch().Enable();
    }
}
