using EFT;
using EFT.InventoryLogic;

internal sealed class PovadyrBossWeaponSelector(BotOwner bot)
{
    private bool _forcing;

    public bool IsLocked { get; private set; }
    public EquipmentSlot LockedSlot { get; private set; }

    public bool CanChangeToSlot(EquipmentSlot slot)
    {
        return !IsLocked || _forcing || slot == LockedSlot;
    }

    public void ForceSwapAndLock()
    {
        if (IsLocked)
        {
            return;
        }

        var selector = bot.WeaponManager.Selector;
        LockedSlot = selector._lastEquipmentSlot;
        if (selector._canChangeToSecondWeapons && LockedSlot != EquipmentSlot.SecondPrimaryWeapon)
        {
            _forcing = true;
            if (selector.TryChangeToSlot(selector._secondWeapon, false))
            {
                LockedSlot = EquipmentSlot.SecondPrimaryWeapon;
            }

            _forcing = false;
        }

        IsLocked = true;
        bot.WeaponManager.UnderbarrelLauncherController._disableUnderballer = true;
    }
}
