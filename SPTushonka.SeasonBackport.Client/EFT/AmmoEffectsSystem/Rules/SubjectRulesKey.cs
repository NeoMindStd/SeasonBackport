using System;

namespace EFT.AmmoEffectsSystem.Rules;

public readonly struct SubjectRulesKey(EPlayerSide side, bool hasRole, WildSpawnType role, string profileId) : IEquatable<SubjectRulesKey>
{
    private readonly EPlayerSide _side = side;
    private readonly bool _hasRole = hasRole;
    private readonly WildSpawnType _role = hasRole ? role : default;
    private readonly string _profileId = profileId;

    public EPlayerSide Side => _side;

    public bool HasRole => _hasRole;

    public WildSpawnType Role => _role;

    public string ProfileId => _profileId;

    public bool Equals(SubjectRulesKey other)
    {
        return _side == other._side && _hasRole == other._hasRole && _role == other._role && _profileId == other._profileId;
    }

    public override bool Equals(object obj)
    {
        return obj is SubjectRulesKey other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_side, _hasRole, _role, _profileId);
    }
}
