using System.Collections.Generic;
using EFT.Hideout;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.SeasonBackport.ItemMenu;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.HideoutStyles;

internal static class HideoutStylesFeature
{
    private static readonly string[] Floors = ["GermanyFloor", "UntarFloor", "OldRussianFloor"];
    private static readonly string[] Walls = ["GermanyWall", "UntarAbandonedWall", "UntarWall", "OldRussianWall"];
    private static readonly string[] Ceilings = ["GermanyCeiling", "UntarCeiling", "OldRussianCeiling"];
    private static readonly string[] Targets = ["TargetGuy", "TargetHeart", "TargetHostage"];

    private static PrefabBundle _bundle;

    public static void Enable(PrefabBundle bundle)
    {
        _bundle = bundle;
        new HideoutIconPatch().Enable();
        new RangeTargetPatch().Enable();
        new MannequinPosePatch().Enable();
    }

    public static RuntimeAnimatorController LoadPoses()
    {
        return _bundle.Load<RuntimeAnimatorController>("mannequin_animator_controller")?.KeepLoaded();
    }

    public static void AddPictures(HideoutCustomizationIcons icons)
    {
        if (icons.Floors.ContainsKey(Floors[0]))
        {
            return;
        }

        AddIcons(icons.Floors, Floors);
        AddIcons(icons.Walls, Walls);
        AddIcons(icons.Ceilings, Ceilings);
        AddIcons(icons.ShootingRangeMarks, Targets);

        foreach (var name in Targets)
        {
            var texture = _bundle.Load<Texture2D>(name);
            if (texture != null)
            {
                icons.ShootingRangeMarkTextures[name] = texture.KeepLoaded();
            }
        }
    }

    private static void AddIcons(Il2CppSystem.Collections.Generic.Dictionary<string, Sprite> icons, IReadOnlyList<string> names)
    {
        foreach (var name in names)
        {
            icons[name] = EmbeddedSprites.Get($"HideoutStyles.{name}");
        }
    }
}
