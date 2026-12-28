using System.Collections.Generic;
using BepInEx.Logging;
using EFT.UI;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Characters;

internal static class SeasonSlot
{
    private const string Season = "InfoPart/CharacterInfo/CommonInfo/SeasonalInfo/SeasonPart/";
    private const string Perk = Season + "Perks Scroll View/Viewport/Perks/PerkTemplate/";

    private static readonly Color32 SeasonColor = new(56, 132, 190, 255);

    private static readonly Dictionary<string, string> Sprites = new()
    {
        ["BgGlow/Idle/Frame1"] = "pvp_season2_glow_idle_0",
        ["BgGlow/Idle/Frame2"] = "pvp_season2_glow_idle_1",
        ["BgGlow/Idle/Frame3"] = "pvp_season2_glow_idle_2",
        ["BgGlow/Hover/Frame1"] = "pvp_season2_glow_hover_0",
        ["BgGlow/Hover/Frame2"] = "pvp_season2_glow_hover_1",
        ["BgGlow/Hover/Frame3"] = "pvp_season2_glow_hover_2",
        ["BgImage"] = "CharacterSelectionView_Season2BackgroundType_Card",
        ["View/Empty/Idle"] = "S2_CharacterSelectionView_CoolGuys_Idle",
        ["View/Empty/Hover"] = "S2_CharacterSelectionView_CoolGuys_Hover",
        ["InfoPart/Header/ModeIcon/Icon"] = "CharacterSelectionView_S2GameMode_Icon",
        [Season + "HeaderContainer/Header"] = "S2_UNTARcontrol_Logo_1970x490",
    };

    private static readonly Dictionary<string, byte> Alphas = new()
    {
        ["InfoPart/Header/Texts/Title"] = 255,
        ["InfoPart/Header/Texts/Type"] = 153,
        [Season + "Background"] = 13,
        [Season + "HeaderContainer"] = 204,
        [Perk + "Icon"] = 255,
        [Perk + "Text (TMP)"] = 153,
    };

    private static PrefabBundle _bundle;
    private static Transform _slot;

    public static void Init(ManualLogSource logger)
    {
        _bundle = new PrefabBundle("screens14_seasonslot", logger);
    }

    public static void Fit(CharacterSelectionScreen screen)
    {
        var slot = screen._seasonSlotView.transform;
        if (_slot == slot || !_bundle.Exists)
        {
            return;
        }

        _slot = slot;
        foreach (var path in Sprites.Keys)
        {
            slot.Find(path).GetComponent<Image>().sprite = _bundle.Load<Sprite>(Sprites[path]);
        }

        foreach (var path in Alphas.Keys)
        {
            var color = SeasonColor;
            color.a = Alphas[path];
            slot.Find(path).GetComponent<Graphic>().color = color;
        }

        slot.Find(Season + "HeaderContainer/Header").Cast<RectTransform>().sizeDelta = new Vector2(300f, 132f);

        var separator = slot.Find(Season + "Separator");
        separator.Cast<RectTransform>().MoveTo(0f, -17.4f);
        separator.GetComponent<Image>().color = new Color(0.297f, 0.482f, 1f);
    }
}
