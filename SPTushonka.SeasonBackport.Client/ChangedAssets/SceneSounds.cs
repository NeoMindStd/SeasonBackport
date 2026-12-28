using System;
using Audio.AmbientSubsystem;
using EFT;
using EFT.UI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SPTushonka.SeasonBackport.ChangedAssets;

internal static class SceneSounds
{
    private const string RoomTone = "amb_ground_zero_roomtone_small";
    private const string ServerLoop = "amb_servers_loop2";
    private const string LaboratoryServerLoop = "amb_servers_loop2_laboratory";
    private const string LaboratoryScene = "Laboratory_Sound";
    private const string MenuTrack = "track12";

    public static void Change()
    {
        foreach (var room in Object.FindObjectsOfType<SpatialAudioRoom>(true))
        {
            var ambient = room.AmbientData;
            if (ambient != null && HasName(ambient.RoomTone, RoomTone))
            {
                ambient.RoomTone = Load(RoomTone);
            }
        }

        foreach (var player in Object.FindObjectsOfType<LoopAmbientSoundPlayer>(true))
        {
            if (HasName(player._loopClip, ServerLoop))
            {
                player._loopClip = Load(ServerLoop);
            }
        }

        foreach (var source in Object.FindObjectsOfType<AudioSource>(true))
        {
            if (HasName(source.clip, ServerLoop))
            {
                ChangeServerLoop(source);
            }
        }
    }

    public static void ChangeMenuTrack(MenuEnvironmentAudioCatalog catalog)
    {
        if (catalog == null)
        {
            return;
        }

        foreach (var type in Enum.GetValues<EEnvironmentUIType>())
        {
            if (!catalog.TryGet(type, out var set) || set.Music == null)
            {
                continue;
            }

            for (var i = 0; i < set.Music.Length; i++)
            {
                if (HasName(set.Music[i], MenuTrack))
                {
                    set.Music[i] = Load(MenuTrack);
                }
            }
        }
    }

    // A source stops when its clip changes
    private static void ChangeServerLoop(AudioSource source)
    {
        var playing = source.isPlaying;
        source.clip = Load(source.gameObject.scene.name == LaboratoryScene ? LaboratoryServerLoop : ServerLoop);
        if (playing)
        {
            source.Play();
        }
    }

    private static AudioClip Load(string name)
    {
        return ChangedAssetsFeature.Bundle.Load<AudioClip>(name);
    }

    private static bool HasName(AudioClip clip, string name)
    {
        return clip != null && clip.name == name;
    }
}
