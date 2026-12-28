using System.Collections.Generic;
using System.Text.Json.Serialization;
using Comfort.Common;
using SPTushonka.SeasonBackport.Json;

namespace EFT.BodyHitReactions;

[JsonConverter(typeof(BodyHitReactionsConfigConverter))]
public sealed class BodyHitReactionsConfig
{
    private const string FieldName = "BodyHitReactions";

    private static GlobalConfiguration _source;
    private static BodyHitReactionsConfig _config;

    /// <summary>
    ///     Settings the server sent, a field of <c>GlobalConfiguration</c> in 1.4
    /// </summary>
    public static BodyHitReactionsConfig Instance
    {
        get
        {
            var configuration = Singleton<GlobalConfiguration>.Instance;
            if (_source?.Pointer != configuration.Pointer)
            {
                _source = configuration;
                _config = ExtraFields.Read<BodyHitReactionsConfig>(configuration, FieldName);
            }

            return _config;
        }
    }

    public Dictionary<EBodyHitReactionId, string> Effects { get; } = [];
    public Dictionary<WildSpawnType, List<EBodyHitReactionId>> Roles { get; } = [];
    public Dictionary<WildSpawnType, List<EBodyHitReactionId>> ForceOnly { get; } = [];

    internal static void Watch()
    {
        ExtraFields.Watch<GlobalConfiguration>(FieldName);
    }

    public bool IsForceOnly(WildSpawnType role, EBodyHitReactionId id)
    {
        return ForceOnly.TryGetValue(role, out var ids) && ids.Contains(id);
    }

    public void ApplyForceOnly(BodyHitReaction[] reactions, WildSpawnType role)
    {
        foreach (var reaction in reactions)
        {
            if (reaction != null)
            {
                reaction.ForceOnly = IsForceOnly(role, reaction.Id);
            }
        }
    }
}
