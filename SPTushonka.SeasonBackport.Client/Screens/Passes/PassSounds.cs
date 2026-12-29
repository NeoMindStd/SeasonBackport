using BepInEx.Logging;
using EFT.UI;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class PassSounds
{
    public const EUISoundType WidgetHover = (EUISoundType)1400;
    public const EUISoundType WidgetClick = (EUISoundType)1401;
    public const EUISoundType CardHover = (EUISoundType)1402;
    public const EUISoundType SelectHover = (EUISoundType)1403;
    public const EUISoundType SelectClick = (EUISoundType)1404;
    public const EUISoundType RewardStamp = (EUISoundType)1405;

    private const float WidgetClickVolume = 0.85f;
    private const float RewardStampVolume = 0.9f;

    private static PrefabBundle _bundle;
    private static AudioClip _widgetClick;
    private static AudioClip _rewardStamp;

    public static void Init(ManualLogSource logger)
    {
        _bundle = new PrefabBundle("screens14_sounds", logger);
    }

    // The sound list is filled some time after the plugin has loaded
    public static void Register()
    {
        if (_widgetClick != null || !GUISounds.Exist(out var sounds))
        {
            return;
        }

        _widgetClick = Add(sounds, WidgetClick, "season_02_widget_click");
        Add(sounds, WidgetHover, "season_02_widget_hover");
        Add(sounds, CardHover, "season_02_bp_card_hover");
        Add(sounds, SelectHover, "season_02_character_select_hover");
        Add(sounds, SelectClick, "season_02_character_select_click");
        _rewardStamp = Add(sounds, RewardStamp, "season_02_bp_reward_stamp");
    }

    public static void Play(EUISoundType sound)
    {
        if (GUISounds.Exist(out var sounds))
        {
            sounds.PlayUISound(sound);
        }
    }

    public static void PlayRewardStamp()
    {
        Play(_rewardStamp, RewardStampVolume);
    }

    public static void ApplySelect(ButtonFeedback button)
    {
        button._hoverSound = SelectHover;
        button._clickSound = SelectClick;
    }

    public static void ApplyWidget(SeasonWidget widget)
    {
        widget._hoverSound = WidgetHover;
        widget._onPointerClickSound = false;
        widget.OnClick.Subscribe(new System.Action(PlayWidgetClick));
    }

    private static void PlayWidgetClick()
    {
        Play(_widgetClick, WidgetClickVolume);
    }

    private static void Play(AudioClip clip, float volume)
    {
        if (GUISounds.Exist(out var sounds))
        {
            sounds.PlaySound(clip, false, false, volume);
        }
    }

    private static AudioClip Add(GUISounds sounds, EUISoundType type, string name)
    {
        var clip = _bundle.Load<AudioClip>(name);
        clip.hideFlags = HideFlags.DontUnloadUnusedAsset;
        sounds._UISounds._UIClipsIndex[type] = clip;
        return clip;
    }
}
