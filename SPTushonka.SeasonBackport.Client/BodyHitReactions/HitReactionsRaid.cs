using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.BodyHitReactions;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace SPTushonka.SeasonBackport.BodyHitReactions;

/// <summary>
///     Holds what 1.4 keeps in <c>PlayerBody.HitReactions</c> and <c>ClientGameWorld.BodyHitEffectPresetLoader</c>
/// </summary>
public class HitReactionsRaid(IntPtr pointer) : MonoBehaviour(pointer)
{
    private readonly Dictionary<IntPtr, BodyHitReaction[]> _reactions = [];
    private readonly BodyHitEffectPresetLoader _loader = new();

    /// <summary>
    ///     Runs when a reaction starts without a hit
    /// </summary>
    public static event Action<Player, EBodyHitReactionId, EBodyPartColliderType, bool> Forced;

    public static HitReactionsRaid Current { get; private set; }

    /// <summary>
    ///     Prepares the hit reactions of a bot. Does nothing when his role has none
    /// </summary>
    /// <param name="player">Bot who was created just now</param>
    public static void Add(Player player)
    {
        var role = player.Profile.Info.Settings.Role;
        var config = BodyHitReactionsConfig.Instance;
        if (config == null || !config.Roles.ContainsKey(role))
        {
            return;
        }

        if (Current == null)
        {
            Current = Singleton<GameWorld>.Instance.gameObject.AddComponent<HitReactionsRaid>();
        }

        _ = Current.AddHitEffects(player, role);
    }

    /// <summary>
    ///     Tells the reactions of a player about a hit
    /// </summary>
    /// <param name="player">Player who was hit</param>
    /// <param name="damageInfo">Damage of the hit</param>
    /// <param name="colliderType">Collider that was hit</param>
    /// <param name="suppressedFeedback">Feedback the ammo switches off</param>
    [HideFromIl2Cpp]
    public void Notify(Player player, DamageInfo damageInfo, EBodyPartColliderType colliderType, EHitFeedbackSuppress suppressedFeedback)
    {
        if (!_reactions.TryGetValue(player.PlayerBody.Pointer, out var reactions))
        {
            return;
        }

        BodyHitContext context = new(damageInfo, colliderType, player.PlayerBones, true, suppressedFeedback);
        foreach (var reaction in reactions)
        {
            if (reaction != null)
            {
                reaction.Handle(context);
            }
        }
    }

    /// <summary>
    ///     Starts a reaction without a hit
    /// </summary>
    /// <param name="player">Player who shows the reaction</param>
    /// <param name="id">Reaction to start</param>
    /// <param name="colliderType">Collider it starts at</param>
    /// <param name="penetrated">Whether it counts as a penetration</param>
    /// <returns>Whether the player has the reaction</returns>
    [HideFromIl2Cpp]
    public bool Force(Player player, EBodyHitReactionId id, EBodyPartColliderType colliderType, bool penetrated)
    {
        if (!_reactions.TryGetValue(player.PlayerBody.Pointer, out var reactions))
        {
            return false;
        }

        BodyHitContext context = new(colliderType, player.PlayerBones, 0f, penetrated, true);
        var isForced = false;
        foreach (var reaction in reactions)
        {
            if (reaction != null && reaction.Id == id)
            {
                reaction.ForceHandle(context);
                isForced = true;
            }
        }

        if (isForced)
        {
            Forced?.Invoke(player, id, colliderType, penetrated);
        }

        return isForced;
    }

    [HideFromIl2Cpp]
    internal void OnDeath(PlayerBody playerBody)
    {
        if (!_reactions.TryGetValue(playerBody.Pointer, out var reactions))
        {
            return;
        }

        foreach (var reaction in reactions)
        {
            if (reaction != null)
            {
                reaction.OnDeath();
            }
        }
    }

    [HideFromIl2Cpp]
    internal void DestroyHitEffects(PlayerBody playerBody)
    {
        if (!_reactions.Remove(playerBody.Pointer, out var reactions))
        {
            return;
        }

        foreach (var reaction in reactions)
        {
            if (reaction != null)
            {
                Destroy(reaction.gameObject);
            }
        }
    }

    [HideFromIl2Cpp]
    private async Task AddHitEffects(Player player, WildSpawnType role)
    {
        try
        {
            await _loader.Load(true, role);
            if (this == null || player == null)
            {
                return;
            }

            var playerBody = player.PlayerBody;
            DestroyHitEffects(playerBody);
            List<BodyHitReaction> reactions = [];
            foreach (var preset in _loader.Get(true, role))
            {
                GameObject holder = new(preset.name);
                holder.transform.SetParent(playerBody.transform, false);
                var effect = holder.AddComponent<BodyHitEffect>();
                effect.Setup(preset);
                effect.Init(playerBody);
                reactions.Add(effect);
            }

            _reactions[playerBody.Pointer] = [.. reactions];
            BodyHitReactionsConfig.Instance.ApplyForceOnly(_reactions[playerBody.Pointer], role);
        }
        catch (Exception exception)
        {
            BodyHitReactionsFeature.Log.LogError(exception);
        }
    }

    private void OnDestroy()
    {
        Current = null;
        _loader.Dispose();
    }
}
