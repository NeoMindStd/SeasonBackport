using System.Collections.Generic;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EFT;
using EFT.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.SeasonBackport.Json;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Backgrounds;

internal sealed record MenuBackground(
    EEnvironmentUIType Type,
    string Name,
    string Prefab,
    string Music,
    EMenuPlaylistMode Mode,
    string Ambient
);

internal static class MenuBackgrounds
{
    private static readonly MenuBackground[] _all =
    [
        new((EEnvironmentUIType)13, "Season02UNTAR01EnvironmentUiType", "UNTAR_01", "track13", EMenuPlaylistMode.Mix, "amb_menu_untar_01"),
        new(
            (EEnvironmentUIType)14,
            "Season02UNTAR02EnvironmentUiType",
            "UNTAR_02",
            "track13",
            EMenuPlaylistMode.Replace,
            "amb_menu_untar_02"
        ),
        new((EEnvironmentUIType)15, "Season02EndOfLineEnvironmentUiType", "EOL", null, EMenuPlaylistMode.Replace, "amb_menu_eol"),
    ];

    private static PrefabBundle _audio;

    public static PrefabBundle Scenes { get; private set; }

    public static void Init(ManualLogSource logger)
    {
        Scenes = new PrefabBundle("screens14_backgrounds", logger);
        _audio = new PrefabBundle("screens14_menuaudio", logger);

        Dictionary<EEnvironmentUIType, string> names = [];
        foreach (var background in _all)
        {
            names[background.Type] = background.Name;
        }

        EnumNames.Inject(names);
        IL2CPPChainloader.Instance.Finished += () => EnumNames.Refresh(names);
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
