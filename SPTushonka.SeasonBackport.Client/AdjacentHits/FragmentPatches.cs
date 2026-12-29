using System.Reflection;
using EFT.Ballistics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.AdjacentHits;

internal class FragmentCreatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
#pragma warning disable SPT0002 // The shots of grenades have no parent
        return AccessTools.Method(typeof(Shot), nameof(Shot.Create));
#pragma warning restore SPT0002
    }

    [PatchPrefix]
    public static void Prefix(ref Vector3 origin, Vector3 direction, Shot parent, out RaycastHit? __state)
    {
        __state = null;
        if (
            parent?.BulletState is Shot.EBulletState.FragmentationHit or Shot.EBulletState.DeviationHit
            && ShotAdjacentHits.TryFind(parent, direction, out var hit)
        )
        {
            origin = parent.HitPoint;
            __state = hit;
        }
    }

    [PatchPostfix]
    public static void Postfix(Shot __result, RaycastHit? __state)
    {
        ShotAdjacentHits.Set(__result, __state);
    }
}

internal class FragmentCollisionPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Shot), nameof(Shot.CheckCollision), [typeof(Vector3), typeof(Vector3)]);
    }

    [PatchPrefix]
    public static bool Prefix(Shot __instance, ref bool __result)
    {
        if (!ShotAdjacentHits.TryApply(__instance))
        {
            return true;
        }

        __result = true;
        return false;
    }
}
