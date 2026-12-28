using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Bundles;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Povodyr;

public class PhantomEyesRaid(IntPtr pointer) : MonoBehaviour(pointer)
{
    private const string PrefabName = "PhantomEyesContainer";
    private const string EyesBone = "Eyes";

    private static PhantomEyesRaid _current;

    private readonly RetainedBundle _bundle = new("backport14/phantom_eyes.bundle");
    private readonly List<Player> _waiting = [];

    /// <summary>
    ///     Gives a phantom his glowing eyes. Does nothing for other roles
    /// </summary>
    /// <param name="player">Player who was created just now</param>
    public static void Add(Player player)
    {
        if (player.Profile.Info.Settings.Role != PovodyrRoles.Phantom)
        {
            return;
        }

        if (_current == null)
        {
            _current = Create();
        }

        _current._waiting.Add(player);
    }

    private static PhantomEyesRaid Create()
    {
        if (!ClassInjector.IsTypeRegisteredInIl2Cpp<PhantomEyesRaid>())
        {
            ClassInjector.RegisterTypeInIl2Cpp<PhantomEyesRaid>();
            ClassInjector.RegisterTypeInIl2Cpp<PhantomEyes>();
        }

        return Singleton<GameWorld>.Instance.gameObject.AddComponent<PhantomEyesRaid>();
    }

    private void Update()
    {
        if (_waiting.Count == 0 || !_bundle.IsLoaded)
        {
            return;
        }

        var players = _waiting.ToArray();
        _waiting.Clear();
        var prefab = _bundle.Get<GameObject>(PrefabName);
        if (prefab == null)
        {
            return;
        }

        foreach (var player in players)
        {
            var bone = player == null ? null : player.PlayerBones.Head.Original.Find(EyesBone);
            if (bone != null)
            {
                var eyes = Instantiate(prefab, bone, false);
                eyes.AddComponent<PhantomEyes>();
                eyes.SetActive(true);
            }
        }
    }

    private void OnDestroy()
    {
        _current = null;
        _bundle.Release();
    }
}
