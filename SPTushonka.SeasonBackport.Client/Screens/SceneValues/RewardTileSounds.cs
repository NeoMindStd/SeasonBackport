using EFT.UI;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.SceneValues;

internal static class RewardTileSounds
{
    public static void Add(Transform tile)
    {
        AddTo(tile, "BarterInfo", EUISoundType.SeasonInfoButtonClick);
        AddTo(tile, "InfoButton/ShowInfo", EUISoundType.SeasonInfoButtonClick);
        AddTo(tile, "InfoButton/CraftInfo", EUISoundType.SeasonInfoButtonClick);
        AddTo(tile, "InfoButton/PlaySound", EUISoundType.ButtonClick);
    }

    private static void AddTo(Transform tile, string name, EUISoundType click)
    {
        var button = tile.Find($"RewardViewContent/{name}").gameObject;
        if (button.GetComponent<ButtonFeedback>() != null)
        {
            return;
        }

        var feedback = button.AddComponent<ButtonFeedback>();
        feedback._onPointerEnterSound = true;
        feedback._hoverSound = EUISoundType.ButtonOver;
        feedback._onPointerClickSound = true;
        feedback._clickSound = click;
    }
}
