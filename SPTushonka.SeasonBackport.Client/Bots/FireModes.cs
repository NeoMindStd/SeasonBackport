using EFT.InventoryLogic;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bots;

internal static class FireModes
{
    extension(BotWeaponManager manager)
    {
        public void BlockAutomaticFireFrom(Vector3 from)
        {
            var distance = manager.distanceToOffAutomaticFire;
            if (distance <= 0.1f || (from - manager._owner.Position).sqrMagnitude <= distance * distance)
            {
                return;
            }

            manager._blockAutoFireUntil = Time.time + BotWeaponManager.BLOCK_AUTO_FIRE_PERIOD;
            manager.TrySwitchToSingle(manager._currentWeaponInfo.weapon);
        }

        public void ChooseFireMode(Weapon weapon)
        {
            manager._canBeAutomatic = TryGetAutoFireMode(weapon, out var automatic);
            if (!manager._canBeAutomatic)
            {
                return;
            }

            var current = weapon.FireMode.FireMode;
            if (!manager.CanFireAutomatically())
            {
                if (current == automatic && manager.TrySwitchToSingle(weapon))
                {
                    manager._blockAutoFireUntil = Time.time + BotWeaponManager.BLOCK_AUTO_FIRE_PERIOD;
                }

                return;
            }

            var settings = manager._owner.Settings.FileSettings;
            if (current == automatic || MyExtensions.RandomInclude(0, 100) > settings.Shoot.CHANCE_TO_CHANGE_TO_AUTOMATIC_FIRE_100)
            {
                return;
            }

            manager._currentWeaponInfo.ChangeFireMode(automatic);
            if (automatic == Weapon.EFireMode.fullauto && !manager._isScatteringFixed)
            {
                manager._isScatteringFixed = true;
                settings.Core.ScatteringPerMeter *= settings.Shoot.AUTOMATIC_FIRE_SCATTERING_COEF;
            }
        }

        private bool CanFireAutomatically()
        {
            var isAllowed = manager._blockAutoFireUntil < Time.time;
            var enemy = manager._owner.Memory.GoalEnemy;
            var distanceToOff = manager.distanceToOffAutomaticFire;
            if (enemy == null || distanceToOff <= 0f)
            {
                return isAllowed;
            }

            return isAllowed ? enemy.Distance <= distanceToOff : enemy.Distance < manager.distanceToOnAutomaticFire;
        }

        private bool TrySwitchToSingle(Weapon weapon)
        {
            if (
                weapon?.FireMode.FireMode is not (Weapon.EFireMode.fullauto or Weapon.EFireMode.semiauto)
                || !HasFireMode(weapon, Weapon.EFireMode.single)
            )
            {
                return false;
            }

            manager._currentWeaponInfo.ChangeFireMode(Weapon.EFireMode.single);
            return true;
        }
    }

    private static bool TryGetAutoFireMode(Weapon weapon, out Weapon.EFireMode mode)
    {
        mode = HasFireMode(weapon, Weapon.EFireMode.fullauto) ? Weapon.EFireMode.fullauto : Weapon.EFireMode.semiauto;
        return HasFireMode(weapon, mode);
    }

    private static bool HasFireMode(Weapon weapon, Weapon.EFireMode mode)
    {
        foreach (var known in weapon.WeapFireType)
        {
            if (known == mode)
            {
                return true;
            }
        }

        return false;
    }
}
