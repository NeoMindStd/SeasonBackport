using BepInEx.Logging;
using EFT;
using EFT.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Backgrounds;

internal sealed record MenuBackground(
    string Id,
    EEnvironmentUIType Type,
    string Prefab,
    string NameKey,
    string Music,
    EMenuPlaylistMode Mode,
    string Ambient
);

internal static class MenuBackgrounds
{
    private static readonly MenuBackground[] _all =
    [
        new(
            "6b1bb10a6d1f80000a0d583e",
            (EEnvironmentUIType)13,
            "UNTAR_01",
            "Season02UNTAR01EnvironmentUiType",
            "track13",
            EMenuPlaylistMode.Mix,
            "amb_menu_untar_01"
        ),
        new(
            "6b1bb1246d1f80000a0d5841",
            (EEnvironmentUIType)14,
            "UNTAR_02",
            "Season02UNTAR02EnvironmentUiType",
            "track13",
            EMenuPlaylistMode.Replace,
            "amb_menu_untar_02"
        ),
        new(
            "6b1bb1374163ba53b00ef049",
            (EEnvironmentUIType)15,
            "EOL",
            "Season02EndOfLineEnvironmentUiType",
            null,
            EMenuPlaylistMode.Replace,
            "amb_menu_eol"
        ),
    ];

    private static PrefabBundle _audio;

    public static PrefabBundle Scenes { get; private set; }

    public static void Init(ManualLogSource logger)
    {
        Scenes = new PrefabBundle("screens14_backgrounds", logger);
        _audio = new PrefabBundle("screens14_menuaudio", logger);
    }

    public static MenuBackground Find(EEnvironmentUIType type)
    {
        foreach (var background in _all)
        {
            if (background.Type == type)
            {
                return background;
            }
        }

        return null;
    }

    public static void SetTypes(CustomizationSolver solver)
    {
        foreach (var item in solver.EnvironmentUIs)
        {
            var id = item.Id.ToString();
            foreach (var background in _all)
            {
                if (background.Id == id)
                {
                    item.EnvironmentUIType = background.Type;
                }
            }
        }
    }

    public static void AddAudio(MenuEnvironmentAudioCatalog catalog)
    {
        if (catalog == null || !_audio.Exists)
        {
            return;
        }

        foreach (var background in _all)
        {
            var ambient = _audio.Load<AudioClip>(background.Ambient);
            if (ambient == null)
            {
                continue;
            }

            AudioClip[] music = background.Music == null ? [] : [_audio.Load<AudioClip>(background.Music)];
            catalog.EnvironmentAudioByType[background.Type] = new MenuEnvironmentAudioSet
            {
                Music = new Il2CppReferenceArray<AudioClip>(music),
                Mode = background.Mode,
                Ambient = ambient,
            };
        }

        if (catalog.TryGet(EEnvironmentUIType.Halloween2026EnviromentUiType, out var halloween))
        {
            halloween.Mode = EMenuPlaylistMode.Mix;
        }
    }
}
