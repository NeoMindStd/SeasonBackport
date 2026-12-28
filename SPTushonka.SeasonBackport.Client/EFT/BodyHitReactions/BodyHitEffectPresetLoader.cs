using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.DependencyManager;
using Diz.Resources;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;
using IKeys = Il2CppSystem.Collections.Generic.IEnumerable<string>;

namespace EFT.BodyHitReactions;

public sealed class BodyHitEffectPresetLoader : IDisposable
{
    private readonly Dictionary<EBodyHitReactionId, DependencyGraph<IEasyBundle>.Token> _tokens = [];
    private readonly Dictionary<EBodyHitReactionId, BodyHitEffectPreset> _presets = [];
    private bool _disposed;

    /// <summary>
    ///     Loads the presets of a role
    /// </summary>
    /// <param name="isAi">Whether the player is a bot, others have no presets</param>
    /// <param name="role">Role of the bot</param>
    public async Task Load(bool isAi, WildSpawnType role)
    {
        var config = BodyHitReactionsConfig.Instance;
        if (_disposed || !isAi || config == null || !config.Roles.TryGetValue(role, out var ids) || ids.Count == 0)
        {
            return;
        }

        List<Task> tasks = new(ids.Count);
        foreach (var id in ids)
        {
            if (!config.Effects.TryGetValue(id, out var path))
            {
                continue;
            }

            if (!_tokens.TryGetValue(id, out var token))
            {
                token = Singleton<IEasyAssets>.Instance.Retain(new Il2CppStringArray([path]).Cast<IKeys>(), null, default);
                _tokens[id] = token;
            }

            tasks.Add(EasyAssetsExtensions.LoadBundles(token).AsManaged());
        }

        await Task.WhenAll(tasks);
        if (_disposed)
        {
            return;
        }

        foreach (var id in ids)
        {
            if (_presets.ContainsKey(id) || !config.Effects.TryGetValue(id, out var path))
            {
                continue;
            }

            var preset = Singleton<IEasyAssets>.Instance.GetAsset<BodyHitEffectPreset>(path);
            if (preset == null)
            {
                Debug.LogWarning($"[BodyHitReactions] Bundle {path} has no BodyHitEffectPreset.");
                continue;
            }

            if (preset.Id != id)
            {
                Debug.LogWarning($"[BodyHitReactions] Bundle {path} is set for {id}, but its preset is {preset.Id}.");
            }

            _presets[id] = preset;
        }
    }

    /// <summary>
    ///     Collects the loaded presets of a role
    /// </summary>
    /// <param name="isAi">Whether the player is a bot, others have no presets</param>
    /// <param name="role">Role of the bot</param>
    /// <returns>The presets, empty when the role has none</returns>
    public List<BodyHitEffectPreset> Get(bool isAi, WildSpawnType role)
    {
        List<BodyHitEffectPreset> presets = [];
        var config = BodyHitReactionsConfig.Instance;
        if (!isAi || config == null || !config.Roles.TryGetValue(role, out var ids))
        {
            return presets;
        }

        foreach (var id in ids)
        {
            if (_presets.TryGetValue(id, out var preset))
            {
                presets.Add(preset);
            }
        }

        return presets;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        foreach (var token in _tokens.Values)
        {
            token.Release();
        }

        _tokens.Clear();
        _presets.Clear();
    }
}
