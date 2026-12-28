using System;
using Comfort.Common;
using EFT;
using EFT.AmmoEffectsSystem;
using EFT.AmmoEffectsSystem.Rules;
using EFT.Ballistics;
using SPTushonka.SeasonBackport.Json;
using SPTushonka.SeasonBackport.Povodyr;

namespace SPTushonka.SeasonBackport.AmmoEffects;

/// <summary>
///     The hit that the game works on right now
/// </summary>
public static class CurrentHit
{
    private const string EnabledField = "AmmoEffectsEnabled";
    private const string RulesField = "GlobalAmmoEffectsRules";

    private static AmmoEffectsHandler _handler;
    private static IntPtr _world;

    /// <summary>
    ///     What the ammo does besides its own damage. Empty while no hit is worked on
    /// </summary>
    public static AmmoDamageInfo Info { get; set; }

    /// <summary>
    ///     Tells whether a shooter can have the rules of a role. A co-op mod has to add the bots that another client runs
    /// </summary>
    public static Func<IPlayer, bool> IsBot { get; set; } = player => player.IsAI;

    /// <summary>
    ///     Runs the effects that start when the shot reaches a body
    /// </summary>
    /// <param name="sourceId">Template id of the ammo</param>
    /// <param name="shooter">Player who fired, may be null</param>
    /// <param name="victim">Player who was hit, may be null</param>
    public static void BeginHit(string sourceId, IObserverToPlayerBridge shooter, IPlayer victim)
    {
        var info = new AmmoDamageInfo { SourceId = sourceId, Player = shooter };
        _handler?.HandleHit(ref info);
        info.SuppressedFeedback |= GetTargetFeedback(victim);
        Info = info;
    }

    /// <summary>
    ///     Runs the effects that start when the shot damages a body
    /// </summary>
    /// <param name="sourceId">Template id of the ammo</param>
    /// <param name="shooter">Player who fired, may be null</param>
    public static void BeginDamage(string sourceId, IObserverToPlayerBridge shooter)
    {
        var info = Info with { SourceId = sourceId, Player = shooter };
        _handler?.HandleEnd(ref info);
        Info = info;
    }

    /// <summary>
    ///     Tells whether the current hit goes without a part of its feedback
    /// </summary>
    /// <param name="feedback">Part to look for</param>
    /// <returns>True when that part is left out</returns>
    public static bool IsSuppressed(EHitFeedbackSuppress feedback)
    {
        return (Info.SuppressedFeedback & feedback) == feedback;
    }

    internal static void Watch()
    {
        ExtraFields.Watch<GlobalConfiguration>(EnabledField, RulesField);
    }

    internal static void Load(GameWorld world)
    {
        Unload();
        var configuration = Singleton<GlobalConfiguration>.Instance;
        if (configuration != null && !ExtraFields.Read<bool>(configuration, EnabledField))
        {
            return;
        }

        _world = world.Pointer;
        _handler = new AmmoEffectsHandler(
            configuration == null ? null : ExtraFields.Read<AmmoEffectsRulesConfig>(configuration, RulesField)
        );
    }

    internal static void Unload(GameWorld world)
    {
        if (_world == world.Pointer)
        {
            Unload();
        }
    }

    private static void Unload()
    {
        _handler?.Dispose();
        _handler = null;
        _world = IntPtr.Zero;
        Info = default;
    }

    private static EHitFeedbackSuppress GetTargetFeedback(IPlayer victim)
    {
        var settings = victim?.Profile?.Info?.Settings;
        return settings != null && settings.Role == PovodyrRoles.Phantom ? EHitFeedbackSuppress.HitBlood : EHitFeedbackSuppress.None;
    }
}
