using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using SPTushonka.Reflection.Il2Cpp;

namespace SPTushonka.SeasonBackport.MagazineCharge;

internal static class PlayerInventoryControllerExtensions
{
    extension(Player.PlayerInventoryController inventory)
    {
        public IDisposable LockItems(Item first, Item second)
        {
            return new ItemsLock(inventory, first, second);
        }

        public float GetMagazineRoundTime(Magazine magazine, bool isUnload)
        {
            var skills = inventory.Profile.Skills;
            var config = Singleton<GlobalConfiguration>.Instance;
            var bonus = isUnload ? skills.MagDrillsUnloadSpeed.Value : skills.MagDrillsLoadSpeed.Value;
            var baseTime = isUnload ? config.BaseUnloadTime : config.BaseLoadTime;
            return baseTime * (100f - bonus + magazine.LoadUnloadModifier) / 100f;
        }

        public bool CanChargeMagazine(Magazine magazine, Ammo ammo)
        {
            using (new ItemsLockBypass())
            {
                return ChargeableMagazines.CanTake(inventory, magazine, ammo);
            }
        }

        public async Task<bool> RunLoadMagazine(
            Ammo ammo,
            Magazine magazine,
            int count,
            bool ignoreRestrictions,
            MagazineProcessOwner owner
        )
        {
            if (owner.Token.IsCancellationRequested)
            {
                return false;
            }

            inventory.StopProcesses();
            using MagazineProcess process = new(inventory, magazine, magazine.Count + count, owner);
            Il2CppSystem.Threading.Tasks.Task<IResult> load;
            using (new ItemsLockBypass())
            {
                load = inventory.LoadMagazine(ammo, magazine, count, ignoreRestrictions);
            }

            var result = await load.AsManaged();
            return result.Succeed;
        }

        public async Task<bool> RunUnloadMagazine(Magazine magazine, MagazineProcessOwner owner)
        {
            if (owner.Token.IsCancellationRequested)
            {
                return false;
            }

            inventory.StopProcesses();
            using MagazineProcess process = new(inventory, magazine, 0, owner);
            Il2CppSystem.Threading.Tasks.Task<IResult> unload;
            using (new ItemsLockBypass())
            {
                unload = inventory.UnloadMagazine(magazine, false);
            }

            var result = await unload.AsManaged();
            return result.Succeed;
        }
    }
}
