using System.Reflection;
using HarmonyLib;
using JBooth.MicroSplat;
using JBooth.MicroSplat.EFT;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Winter.Patches;

public class GroundMaterialPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(MicroSplatSeasons),
            nameof(MicroSplatSeasons.Get),
            [typeof(TextureArrayConfig.Season), typeof(MicroSplatObject.QUALITY)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(
        TextureArrayConfig.Season season,
        MicroSplatObject.QUALITY quality,
        ref MicroSplatSeasonMaterial __result
    )
    {
        if (season != TextureArrayConfig.Season.Winter || RaidSeason.Bundle == null)
        {
            return;
        }

        var asset = quality switch
        {
            MicroSplatObject.QUALITY.HIGH => "ground/highQuality",
            MicroSplatObject.QUALITY.NORMAL => "ground/medQuality",
            _ => "ground/lowQuality",
        };
        __result = RaidSeason.Bundle.Load<MicroSplatSeasonMaterial>(asset);
    }
}
