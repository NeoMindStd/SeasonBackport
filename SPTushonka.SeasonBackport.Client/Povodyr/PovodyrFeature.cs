using BepInEx.Unity.IL2CPP;
using EFT;
using SPTushonka.SeasonBackport.Povodyr.Patches;

namespace SPTushonka.SeasonBackport.Povodyr;

internal static class PovodyrFeature
{
    private const string Voices = "assets/content/audio/phrases/";

    public static void Enable()
    {
        PovodyrRoles.AddNames();
        IL2CPPChainloader.Instance.Finished += PovodyrRoles.AddSettings;
        AddVoices();
        PovodyrSettings.Watch();

        new ComparableRolesPatch().Enable();
        new BossLogicPatch().Enable();
        new BrainPatch().Enable();
        new BossSearchPatch().Enable();
        new HitPatch().Enable();
        new WeaponLockPatch().Enable();
        new RaidStartPatch().Enable();
    }

    private static void AddVoices()
    {
        InGameBundles._phrasesPaths["Boss_Povodyr"] = Voices + "boss_povodyr_voice.bundle";
        InGameBundles._phrasesPaths["Boss_Povodyr_Follower"] = Voices + "boss_povodyr_follower_voice.bundle";
        InGameBundles._phrasesPaths["Boss_Povodyr_Phantom"] = Voices + "boss_povodyr_phantom_voice.bundle";
    }
}
