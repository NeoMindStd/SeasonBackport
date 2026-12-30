using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using AbstractOperation = EFT.InventoryLogic.Operations.AbstractOperation;
using FirearmController = EFT.Player.FirearmController;

namespace SPTushonka.SeasonBackport.ItemModes;

/// <summary>
///     Changes the mode of an item, through the hands when the player holds it and through an inventory operation otherwise
/// </summary>
public static class ItemModeSwitcher
{
    private static readonly HashSet<IntPtr> SkippedAnimators = [];

    /// <summary>
    ///     Raised before the player changes the weapon in their hands from the item menu
    /// </summary>
    public static event Action<Player> HeldItemChanging;

    /// <summary>
    ///     Raised after that change with the sound it made
    /// </summary>
    public static event Action<Player, ModeSound> HeldItemChanged;

    /// <summary>
    ///     Mode changes of this weapon skip the hand animation from now on
    /// </summary>
    /// <param name="firearm">Hands controller of the weapon</param>
    public static void BeginChange(FirearmController firearm)
    {
        SkippedAnimators.Add(firearm.FirearmsAnimator.Pointer);
    }

    /// <summary>
    ///     Mode changes of this weapon show the hand animation again
    /// </summary>
    /// <param name="player">Player who holds the weapon</param>
    /// <param name="firearm">Hands controller of the weapon</param>
    /// <param name="sound">Sound the change made</param>
    public static void EndChange(Player player, FirearmController firearm, ModeSound sound)
    {
        SkippedAnimators.Remove(firearm.FirearmsAnimator.Pointer);
        if (sound == ModeSound.Selector)
        {
            // The game blends the body into the skipped animation and only blends it back when that ends
            player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
        }

        if (sound == ModeSound.Tactical)
        {
            player.PlayTacticalSound();
        }
        else if (sound != ModeSound.None && firearm.WeaponSoundPlayer != null)
        {
            firearm.WeaponSoundPlayer.SoundEventHandler(sound.ToString());
        }
    }

    public static void SetFireMode(InventoryController controller, FireModeComponent component, Weapon.EFireMode mode)
    {
        var firearm = GetFirearm(controller);
        if (firearm == null || firearm.Item.Id != component.Item.Id)
        {
            var result = SetFireModeResult.Create(component, mode);
            Run(
                controller,
                result.CanExecute(controller)
                    ? new SetFireModeOperation(controller.GetAndIncrementNextOperationId(), controller, result)
                    : null
            );
            return;
        }

        ChangeInHands(GetPlayer(controller), firearm, () => firearm.ChangeFireMode(mode) ? ModeSound.Selector : ModeSound.None);
    }

    public static void SetSightMode(InventoryController controller, SightComponent sight, int scope, int mode)
    {
        var firearm = GetFirearm(controller);
        if (firearm == null || !IsPartOf(sight.Item, firearm.Item))
        {
            var result = SetSightModeResult.Create(sight, scope, mode);
            Run(
                controller,
                result.CanExecute(controller)
                    ? new SetSightModeOperation(controller.GetAndIncrementNextOperationId(), controller, result)
                    : null
            );
            return;
        }

        var previousMode = sight.ScopesSelectedModes[scope];
        var state = new ScopeState(sight.Item.Id, mode, scope, sight.ScopesCurrentCalibPointIndexes[scope]);
        ChangeInHands(
            GetPlayer(controller),
            firearm,
            () =>
            {
                firearm.SetScopeMode(new[] { state });
                return sight.ScopesSelectedModes[scope] == previousMode ? ModeSound.None : ModeSound.ModSwitch;
            }
        );
    }

    public static void SetLightState(InventoryController controller, LightComponent light, LightsState state)
    {
        var firearm = GetFirearm(controller);
        if (firearm != null && IsPartOf(light.Item, firearm.Item))
        {
            ChangeInHands(
                GetPlayer(controller),
                firearm,
                () =>
                {
                    firearm.SetLightsState(new[] { state }, false, false);
                    return ModeSound.Tactical;
                }
            );
            return;
        }

        var headLight = GetHeadLight(controller, light.Item);
        if (headLight == null)
        {
            var result = SetLightStateResult.Create(light, state.IsActive, state.LightMode);
            Run(
                controller,
                result.CanExecute(controller)
                    ? new SetLightStateOperation(controller.GetAndIncrementNextOperationId(), controller, result)
                    : null
            );
            return;
        }

        var player = GetPlayer(controller);
        if (!player.IsHeadLightsAnimationActive && player.StateIsSuitableForHandInput)
        {
            headLight.LightMod.SetLightState(state);
            player.SendHeadlightsPacket(false);
            player.SwitchHeadLightsAnimation();
        }
    }

    internal static bool SkipsHandAnimation(FirearmsAnimator animator)
    {
        return SkippedAnimators.Contains(animator.Pointer);
    }

    internal static bool IsHeld(ItemController controller, Item item)
    {
        var held = controller is InventoryController inventory ? inventory.ItemInHands : null;
        return held != null && IsPartOf(item, held);
    }

    internal static TacticalComboVisualController GetHeadLight(ItemController controller, Item item)
    {
        var player = GetPlayer(controller);
        if (player == null || player.HelmetLightControllers == null)
        {
            return null;
        }

        foreach (var headLight in player.HelmetLightControllers)
        {
            if (headLight != null && headLight.LightMod != null && headLight.LightMod.Item.Id == item.Id)
            {
                return headLight;
            }
        }

        return null;
    }

    internal static Player GetPlayer(ItemController controller)
    {
        return controller is Player.PlayerInventoryController inventory ? inventory.Player : null;
    }

    internal static bool IsPartOf(Item item, Item root)
    {
        foreach (var parent in item.GetAllParentItemsAndSelf())
        {
            if (parent.Id == root.Id)
            {
                return true;
            }
        }

        return false;
    }

    private static FirearmController GetFirearm(ItemController controller)
    {
        var player = GetPlayer(controller);
        return player == null ? null : player.HandsController as FirearmController;
    }

    private static void ChangeInHands(Player player, FirearmController firearm, Func<ModeSound> change)
    {
        var sound = ModeSound.None;
        HeldItemChanging?.Invoke(player);
        BeginChange(firearm);
        try
        {
            sound = change();
        }
        finally
        {
            EndChange(player, firearm, sound);
            HeldItemChanged?.Invoke(player, sound);
        }
    }

    private static void Run(ItemController controller, AbstractOperation operation)
    {
        if (operation == null)
        {
            ItemModesFeature.Log.LogWarning("This mode is not possible right now");
            return;
        }

        Action<IResult> report = outcome =>
        {
            if (outcome.Failed)
            {
                ItemModesFeature.Log.LogError($"Could not change the mode: {outcome.Error}");
            }
        };
        controller.Execute(operation, report);
    }
}
