using EFT;
using EFT.Ballistics;

namespace SPTushonka.SeasonBackport.AmmoEffects;

/// <summary>
///     What the ammo effects of a hit add to its <see cref="DamageInfo" />
/// </summary>
public struct AmmoDamageInfo
{
    public string SourceId;
    public IObserverToPlayerBridge Player;
    public float EnergyDamage;
    public EHitFeedbackSuppress SuppressedFeedback;
    public float AimPunchReduction;
    public float BodyDamageReduction;
    public float ArmorDamageReduction;
}
