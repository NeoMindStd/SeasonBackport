using System.Reflection;
using EFT;
using HarmonyLib;
using RenderStackStructure.Core;
using RenderStackStructure.DetailsStructure;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Grass;

public class GrassTramplePatch : ModulePatch
{
    private const float SpeedToDirection = 0.25f;
    private const float MaxDirection = 0.5f;
    private const float SmoothTime = 0.15f;

    private static Vector3 _direction;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GrassTrampler), nameof(GrassTrampler.Update));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        var player = GamePlayerOwner.MyPlayer;
        if (player == null)
        {
            return;
        }

        var details = RenderStackInstance.GetFeature<IDetails>();
        if (details == null || !player.HealthController.IsAlive)
        {
            _direction = Vector3.zero;
            return;
        }

        var direction = player.MovementContext.CharacterController.velocity * SpeedToDirection;
        direction.y = 0f;
        direction = Vector3.ClampMagnitude(direction, MaxDirection);
        _direction = Vector3.Lerp(_direction, direction, 1f - Mathf.Exp(-Time.deltaTime / SmoothTime));
        details.SetTrample(player.Position, _direction);
    }
}
