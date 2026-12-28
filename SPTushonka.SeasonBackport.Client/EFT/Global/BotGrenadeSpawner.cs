using System;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.CameraControl;
using EFT.InventoryLogic;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class BotGrenadeSpawner(BotOwner bot)
{
    private const float FEET_HEIGHT = 0.3f;
    private const float Mass = 0.5f;

    public static event Action<Player, Grenade> Spawned;

    public bool TrySpawnAtFeet(Vector3 position, float prewarm, ThrowWeapType type)
    {
        var player = bot.GetPlayer;
        if (
            !player.HealthController.IsAlive
            || !bot.MinesData.GetFirstGrenade(type, out var item)
            || !TryCreateSettings(item, out var settings)
        )
        {
            return false;
        }

        player.InventoryController.RemoveItem(
            item,
            (Action<IResult>)(
                result =>
                {
                    if (result.Succeed && Singleton<GameWorld>.Instantiated)
                    {
                        Spawn(settings, item, player, position + Vector3.up * FEET_HEIGHT, prewarm);
                    }
                    else
                    {
                        Object.Destroy(settings.gameObject);
                    }
                }
            )
        );
        return true;
    }

    private static bool TryCreateSettings(ThrowWeap item, out GrenadeSettings settings)
    {
        settings = null;
        var instance = Singleton<ObjectsFactory>.Instance.CreateItem(item, ECameraType.Default, null, true);
        if (instance == null)
        {
            return false;
        }

        var prefab = instance.GetComponent<GrenadePrefab>();
        if (prefab != null && prefab.GrenadeItself != null)
        {
            settings = Object.Instantiate(prefab.GrenadeItself);
        }

        AssetPoolObject.ReturnToPool(instance, true);
        return settings != null;
    }

    private static void Spawn(GrenadeSettings settings, ThrowWeap item, Player player, Vector3 position, float prewarm)
    {
        var world = Singleton<GameWorld>.Instance;
        var grenade = world.GrenadeFactory.Create(settings, position, Quaternion.identity, Vector3.zero, item, player.RaidId, prewarm);
        world.RegisterGrenade(grenade);
        grenade.Rigidbody.mass = Mass;
        Singleton<GlobalEventDispatcher>.Instance.ThrowGrenade(grenade, position + Vector3.up, Vector3.zero, Mass);
        Spawned?.Invoke(player, grenade);
    }
}
