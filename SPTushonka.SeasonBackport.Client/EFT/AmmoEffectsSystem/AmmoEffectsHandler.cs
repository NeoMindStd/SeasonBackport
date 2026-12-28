using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.AmmoEffectsSystem.Rules;
using EFT.InventoryLogic;
using SPTushonka.SeasonBackport.AmmoEffects;
using UnityEngine;

namespace EFT.AmmoEffectsSystem;

public sealed class AmmoEffectsHandler : IDisposable
{
    private readonly Dictionary<EAmmoEffectId, AmmoEffectHandler> _handlers;
    private readonly Dictionary<string, IReadOnlyList<IAmmoEffect>> _templateEffects = new(StringComparer.Ordinal);
    private readonly AmmoEffectsRulesHandler _rules;

    public AmmoEffectsHandler(AmmoEffectsRulesConfig config)
    {
        var registry = new AmmoEffectsRegistry();
        _handlers = registry.CreateHandlers();
        CollectTemplateEffects();
        _rules = new AmmoEffectsRulesHandler(registry, config, _templateEffects.Values);
    }

    public void HandleHit(ref AmmoDamageInfo damageInfo)
    {
        RunHit(ResolveDamageEffects(ref damageInfo), ref damageInfo);
    }

    public void HandleEnd(ref AmmoDamageInfo damageInfo)
    {
        RunEnd(ResolveDamageEffects(ref damageInfo), ref damageInfo);
    }

    public void Dispose()
    {
        _handlers.Clear();
        _templateEffects.Clear();
        _rules.Dispose();
    }

    private IReadOnlyList<IAmmoEffect> ResolveDamageEffects(ref AmmoDamageInfo damageInfo)
    {
        if (string.IsNullOrEmpty(damageInfo.SourceId) || !_templateEffects.TryGetValue(damageInfo.SourceId, out var effects))
        {
            return null;
        }

        return _rules.Resolve(effects, damageInfo.Player?.iPlayer);
    }

    private void RunHit(IReadOnlyList<IAmmoEffect> effects, ref AmmoDamageInfo damageInfo)
    {
        if (!HasEffects(effects))
        {
            return;
        }

        for (var i = 0; i < effects.Count; i++)
        {
            if (TryGetHandler(effects[i], EAmmoEffectPhase.Hit, out var handler))
            {
                handler.HandleHit(ref damageInfo, effects[i]);
            }
        }
    }

    private void RunEnd(IReadOnlyList<IAmmoEffect> effects, ref AmmoDamageInfo damageInfo)
    {
        if (!HasEffects(effects))
        {
            return;
        }

        for (var i = 0; i < effects.Count; i++)
        {
            if (TryGetHandler(effects[i], EAmmoEffectPhase.End, out var handler))
            {
                handler.HandleEnd(ref damageInfo, effects[i]);
            }
        }
    }

    private static bool HasEffects(IReadOnlyList<IAmmoEffect> effects)
    {
        return effects != null && effects.Count > 0;
    }

    private bool TryGetHandler(IAmmoEffect effect, EAmmoEffectPhase phase, out AmmoEffectHandler handler)
    {
        return _handlers.TryGetValue(effect.AmmoEffectId, out handler) && (effect.Phases & phase) != 0;
    }

    // AmmoTemplate has no Effects field, so only the rules add effects
    private void CollectTemplateEffects()
    {
        var templates = Singleton<ItemFactory>.Instance?.ItemTemplates;
        if (templates == null)
        {
            Debug.LogWarning("[AmmoEffects] ItemFactory is not ready, ammo effects are disabled.");
            return;
        }

        foreach (var entry in templates)
        {
            var id = entry.Value.TryCast<AmmoTemplate>()?._id.ToString();
            if (!string.IsNullOrEmpty(id))
            {
                _templateEffects[id] = new List<IAmmoEffect>();
            }
        }
    }
}
