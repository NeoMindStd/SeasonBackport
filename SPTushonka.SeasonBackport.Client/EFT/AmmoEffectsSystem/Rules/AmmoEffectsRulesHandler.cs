using System;
using System.Collections.Generic;
using System.Text.Json;
using SPTushonka.SeasonBackport.AmmoEffects;
using UnityEngine;

namespace EFT.AmmoEffectsSystem.Rules;

public sealed class AmmoEffectsRulesHandler : IDisposable
{
    private const string OwnerId = "GlobalAmmoEffectsRules";

    private readonly AmmoEffectsRegistry _registry;
    private readonly AmmoEffectParser _parser;
    private readonly List<AmmoEffectRule> _world;
    private readonly Dictionary<EPlayerSide, List<AmmoEffectRule>> _sides = [];
    private readonly Dictionary<WildSpawnType, List<AmmoEffectRule>> _roles = [];
    private readonly Dictionary<string, List<AmmoEffectRule>> _players = [];
    private readonly Dictionary<SubjectRulesKey, SubjectRules> _subjects = [];
    private readonly SubjectRules _worldSubject;
    private readonly bool _isEmpty;

    public AmmoEffectsRulesHandler(
        AmmoEffectsRegistry registry,
        AmmoEffectsRulesConfig config,
        ICollection<IReadOnlyList<IAmmoEffect>> templateEffects
    )
    {
        _registry = registry;
        _parser = new AmmoEffectParser(registry);
        _world = BuildRules(config?.World);
        BuildSubjectRules(config?.Sides, _sides);
        BuildSubjectRules(config?.Roles, _roles);
        BuildSubjectRules(config?.Players, _players);
        _isEmpty = _world.Count == 0 && _sides.Count == 0 && _roles.Count == 0 && _players.Count == 0;
        if (!_isEmpty)
        {
            List<SubjectRules> subjects = [];
            _worldSubject = GetOrCreateSubject([.. _world], templateEffects, subjects);
            BuildSubjects(templateEffects, subjects);
        }

        if (config == null)
        {
            Debug.LogWarning("[AmmoEffects] GlobalAmmoEffectsRules not found in globals.");
        }
        else
        {
            Debug.Log(
                $"[AmmoEffects] {OwnerId}: world {_world.Count}, sides {_sides.Count}, roles {_roles.Count}, players {_players.Count}, subjects {_subjects.Count}."
            );
        }
    }

    public IReadOnlyList<IAmmoEffect> Resolve(IReadOnlyList<IAmmoEffect> effects, IPlayer player)
    {
        if (effects == null || _isEmpty)
        {
            return effects;
        }

        var subject = GetSubject(player);
        return subject != null && subject.Resolved.TryGetValue(effects, out var resolved) ? resolved : effects;
    }

    public void Dispose()
    {
        _subjects.Clear();
    }

    private SubjectRules GetSubject(IPlayer player)
    {
        if (player == null)
        {
            return _worldSubject;
        }

        var profileId = player.ProfileId;
        if (profileId != null && !_players.ContainsKey(profileId))
        {
            profileId = null;
        }

        var settings = CurrentHit.IsBot(player) ? player.Profile?.Info?.Settings : null;
        var role = settings?.Role ?? default;
        var key = new SubjectRulesKey(player.Side, settings != null && _roles.ContainsKey(role), role, profileId);
        return _subjects.GetValueOrDefault(key);
    }

    private void BuildSubjects(ICollection<IReadOnlyList<IAmmoEffect>> templateEffects, List<SubjectRules> subjects)
    {
        foreach (var side in Enum.GetValues<EPlayerSide>())
        {
            AddSubjects(side, null, templateEffects, subjects);
            foreach (var profileId in _players.Keys)
            {
                AddSubjects(side, profileId, templateEffects, subjects);
            }
        }
    }

    private void AddSubjects(
        EPlayerSide side,
        string profileId,
        ICollection<IReadOnlyList<IAmmoEffect>> templateEffects,
        List<SubjectRules> subjects
    )
    {
        AddSubject(new SubjectRulesKey(side, false, default, profileId), templateEffects, subjects);
        foreach (var role in _roles.Keys)
        {
            AddSubject(new SubjectRulesKey(side, true, role, profileId), templateEffects, subjects);
        }
    }

    private void AddSubject(SubjectRulesKey key, ICollection<IReadOnlyList<IAmmoEffect>> templateEffects, List<SubjectRules> subjects)
    {
        var subject = GetOrCreateSubject(CollectRules(key), templateEffects, subjects);
        if (subject != null)
        {
            _subjects[key] = subject;
        }
    }

    private static SubjectRules GetOrCreateSubject(
        List<AmmoEffectRule> rules,
        ICollection<IReadOnlyList<IAmmoEffect>> templateEffects,
        List<SubjectRules> subjects
    )
    {
        if (rules.Count == 0)
        {
            return null;
        }

        foreach (var known in subjects)
        {
            if (known.HasSameRules(rules))
            {
                return known;
            }
        }

        var subject = new SubjectRules(rules);
        foreach (var effects in templateEffects)
        {
            if (effects != null && !subject.Resolved.ContainsKey(effects))
            {
                subject.Resolved.Add(effects, Apply(effects, rules));
            }
        }

        subjects.Add(subject);
        return subject;
    }

    private List<AmmoEffectRule> CollectRules(SubjectRulesKey key)
    {
        List<AmmoEffectRule> rules = [.. _world];
        if (_sides.TryGetValue(key.Side, out var sideRules))
        {
            rules.AddRange(sideRules);
        }

        if (key.HasRole && _roles.TryGetValue(key.Role, out var roleRules))
        {
            rules.AddRange(roleRules);
        }

        if (key.ProfileId != null && _players.TryGetValue(key.ProfileId, out var playerRules))
        {
            rules.AddRange(playerRules);
        }

        return rules;
    }

    private static List<IAmmoEffect> Apply(IReadOnlyList<IAmmoEffect> effects, List<AmmoEffectRule> rules)
    {
        List<IAmmoEffect> result = [.. effects];
        foreach (var rule in rules)
        {
            rule.Apply(result);
        }

        return result;
    }

    private void BuildSubjectRules<TKey>(
        Dictionary<TKey, List<AmmoEffectRuleConfig>> configs,
        Dictionary<TKey, List<AmmoEffectRule>> result
    )
    {
        if (configs == null)
        {
            return;
        }

        foreach (var (key, subjectConfigs) in configs)
        {
            var rules = BuildRules(subjectConfigs);
            if (rules.Count > 0)
            {
                result[key] = rules;
            }
        }
    }

    private List<AmmoEffectRule> BuildRules(List<AmmoEffectRuleConfig> configs)
    {
        List<AmmoEffectRule> rules = [];
        if (configs == null)
        {
            return rules;
        }

        foreach (var config in configs)
        {
            var rule = config == null ? null : BuildRule(config);
            if (rule != null)
            {
                rules.Add(rule);
            }
        }

        return rules;
    }

    private AmmoEffectRule BuildRule(AmmoEffectRuleConfig config)
    {
        switch (config.Operation)
        {
            case EAmmoEffectRuleOperation.Add:
                return new AddAmmoEffectRule(ParseEffects(config.Effects));
            case EAmmoEffectRuleOperation.Remove:
                return new RemoveAmmoEffectRule(ParseIds(config.EffectIds));
            default:
                Debug.LogWarning($"[AmmoEffects] Unknown rule operation '{config.Operation}' in {OwnerId}.");
                return null;
        }
    }

    private HashSet<EAmmoEffectId> ParseIds(List<string> names)
    {
        HashSet<EAmmoEffectId> ids = [];
        if (names == null)
        {
            return ids;
        }

        foreach (var name in names)
        {
            if (_registry.TryParseId(name, out var id))
            {
                ids.Add(id);
            }
            else
            {
                Debug.LogWarning($"[AmmoEffects] Unknown effect '{name}' in {OwnerId}.");
            }
        }

        return ids;
    }

    private List<IAmmoEffect> ParseEffects(JsonElement json)
    {
        if (json.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
        {
            return [];
        }

        var effects = _parser.ParseEffects(json.GetRawText(), OwnerId);
        foreach (var effect in effects)
        {
            if (effect.Phases == EAmmoEffectPhase.None)
            {
                Debug.LogWarning($"[AmmoEffects] Effect '{effect.AmmoEffectId}' in {OwnerId} has no phases and will never fire.");
            }
        }

        return effects;
    }
}
