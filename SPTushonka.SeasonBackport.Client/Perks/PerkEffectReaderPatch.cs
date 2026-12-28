using System.Collections.Generic;
using System.Reflection;
using EFT.SeasonalPerks;
using HarmonyLib;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Perks;

/// <summary>
///     Reads the perk effects that came with 1.4. Only seasonal characters have perks, the season hub just lists them
/// </summary>
public class PerkEffectReaderPatch : ModulePatch
{
    private static readonly HashSet<string> NewEffects =
    [
        "aiming_sub_effects",
        "empty_profile",
        "health_effect_replace",
        "hear_sound_chance",
        "hideout_area_starting_level",
        "magazine_loss_on_reload",
        "malfunction_repair_without_examine",
        "overweight_limit_offset",
        "padlock_open_time",
        "permanent_health_effect",
        "phrase_chance",
        "pmc_scav_exits",
        "scav_play_disabled",
        "timed_wipe",
        "trader_barter_count_offset",
        "trader_services",
        "trader_starting_standing",
        "trigger_notification",
    ];

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(SeasonalPerkEffectJsonConverter),
            nameof(SeasonalPerkEffectJsonConverter.ReadJson),
            [typeof(JsonReader), typeof(Il2CppSystem.Type), typeof(ISeasonalPerkEffectData), typeof(bool), typeof(JsonSerializer)]
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(ref JsonReader __0, ref ISeasonalPerkEffectData __result)
    {
        var effect = JToken.ReadFrom(__0);
        var effectId = effect.TryCast<JObject>()?["effectId"];
        if (effectId != null && NewEffects.Contains(effectId.ToString()))
        {
            __result = new BackendOnlyPerkEffectData().Cast<ISeasonalPerkEffectData>();
            return false;
        }

        __0 = effect.CreateReader();
        return true;
    }
}
