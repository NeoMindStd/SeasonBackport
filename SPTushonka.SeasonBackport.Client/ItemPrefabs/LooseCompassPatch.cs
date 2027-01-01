using System;
using System.Reflection;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ItemPrefabs;

// End of the Line can spawn a hand-held compass as loose loot. Its instance
// lacks the solid collider expected by GameWorld when it creates a rigidbody.
public class LooseCompassPatch : ModulePatch
{
    private const string CompassId = "5f4f9eb969cdc30ff33f09db";
    private const string ColliderName = "EolLooseCompassCollider";

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.CreateLootWithRigidbody));
    }

    [PatchPrefix]
    private static void PatchPrefix(GameWorld __instance, GameObject __0, Item __1)
    {
        if (__1?.StringTemplateId != CompassId || __0 == null ||
            !string.Equals(__instance.LocationId, "End_of_line", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        // The root has the pickup trigger. Physical shapes belong on children and
        // must be registered with the same pool as the other loose loot meshes.
        var pool = __0.GetComponent<AssetPoolObject>();
        if (pool == null)
        {
            return;
        }

        var previous = __0.transform.Find(ColliderName);
        if (previous != null)
        {
            var reused = previous.GetComponent<BoxCollider>();
            if (reused != null)
            {
                reused.enabled = true;
                Register(pool, reused);
            }

            return;
        }

        foreach (var existing in __0.GetComponentsInChildren<Collider>(true))
        {
            if (existing.enabled && !existing.isTrigger && existing.gameObject.activeInHierarchy)
            {
                return;
            }
        }

        var bounds = GetLocalBounds(__0);
        var child = new GameObject(ColliderName);
        child.transform.SetParent(__0.transform, false);
        var box = child.AddComponent<BoxCollider>();
        box.center = bounds.center;
        box.size = bounds.size;
        Register(pool, box);
    }

    private static Bounds GetLocalBounds(GameObject root)
    {
        var bounds = new Bounds();
        var first = true;
        var toRoot = root.transform.worldToLocalMatrix;
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            // Fit the box in the instance's coordinates, including rotated child meshes.
            var matrix = toRoot * renderer.transform.localToWorldMatrix;
            var local = renderer.localBounds;
            var min = local.min;
            var max = local.max;
            for (var mask = 0; mask < 8; mask++)
            {
                var point = matrix.MultiplyPoint3x4(new Vector3(
                    (mask & 1) == 0 ? min.x : max.x,
                    (mask & 2) == 0 ? min.y : max.y,
                    (mask & 4) == 0 ? min.z : max.z));
                if (first)
                {
                    bounds = new Bounds(point, Vector3.zero);
                    first = false;
                }
                else
                {
                    bounds.Encapsulate(point);
                }
            }
        }

        // Some pooled hand models have no mesh bounds until after their first update.
        // Use a small compass-sized box during creation in that case.
        if (first || bounds.size.x <= 0f || bounds.size.y <= 0f || bounds.size.z <= 0f)
        {
            return new Bounds(Vector3.zero, new Vector3(0.08f, 0.02f, 0.08f));
        }

        return bounds;
    }

    private static void Register(AssetPoolObject pool, BoxCollider box)
    {
        if (pool.Colliders?.Contains(box) == true)
        {
            return;
        }

        pool.StoreCollider(box);
        // StoreCollider alone leaves the compass shape list empty. LootItem
        // needs this list to fit the pickup trigger even when the box is solid.
        var shapes = pool.Colliders ??= new Il2CppSystem.Collections.Generic.List<Collider>();
        if (!shapes.Contains(box))
        {
            shapes.Add(box);
        }
    }
}
