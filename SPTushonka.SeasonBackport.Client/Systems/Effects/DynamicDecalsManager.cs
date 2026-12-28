using EFT.Ballistics;
using SPTushonka.SeasonBackport.Rendering;
using UnityEngine;

namespace Systems.Effects;

/// <summary>
///     Hands the traces of shots, grenades and blood to the decals of the raid
/// </summary>
public static class DynamicDecalsManager
{
    public const int GrenadeId = -1;
    public const int EnvironmentBloodId = -2;
    public const int BleedingId = -3;

    public static void AddImpact(Vector3 position, Vector3 normal, BallisticCollider collider, bool isGrenade)
    {
        var hasCollider = collider != null;
        var parent = hasCollider && !collider.gameObject.isStatic ? collider.transform : null;
        var id = hasCollider ? (int)collider.TypeOfMaterial : 0;
        Add(isGrenade ? GrenadeId : id, position, normal, parent);
    }

    public static void AddEnvironmentBlood(Vector3 position, Vector3 normal)
    {
        Add(EnvironmentBloodId, position, normal, null);
    }

    public static void AddBleeding(Vector3 position, Vector3 normal)
    {
        Add(BleedingId, position, normal, null);
    }

    public static void Clear()
    {
        ImpactDecals.Current?.Clear();
    }

    private static void Add(int id, Vector3 position, Vector3 normal, Transform parent)
    {
        ImpactDecals.Current?.Add(id, position, normal, parent);
    }
}
