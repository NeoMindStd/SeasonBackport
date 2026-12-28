using System;
using Comfort.Common;
using EFT.InventoryLogic;
using Fika.Core.Main.Players;
using HarmonyLib;
using Il2CppInterop.Runtime.Attributes;
using SPTushonka.SeasonBackport.Fika;
using SPTushonka.SeasonBackport.MagazineCharge;

namespace EFT.NextObservedPlayer;

internal sealed class ObservedPlayerMagazineChargeHandsController(IntPtr pointer) : MagazineHandsController(pointer)
{
    private static readonly Action<ObservedPlayer, Func<Player.AbstractHandsController>, Item> ReplaceHands = AccessTools.MethodDelegate<
        Action<ObservedPlayer, Func<Player.AbstractHandsController>, Item>
    >(AccessTools.Method(typeof(ObservedPlayer), "CreateHandsController"));

    private MagazineChargeState _state;
    private Il2CppSystem.Action _onSpawned;
    private Il2CppSystem.Action _onHidden;
    private bool _isHidden;

    [HideFromIl2Cpp]
    public static void Take(ObservedPlayer player, MagazineChargeCommandMessage message)
    {
        if (ResolveMagazine(player, message) == null)
        {
            CoopSupport.Log.LogWarning($"{player.Profile.Nickname} loads the unknown magazine {message.MagazineId}");
            return;
        }

        ReplaceHands(player, () => CreateInstance(player, message), null);
    }

    [HideFromIl2Cpp]
    public void ExecuteMessage(MagazineChargeCommandMessage message)
    {
        _state = message.ToState();
        var previous = Hands.Magazine;
        var magazine = ResolveMagazine(_player, message) ?? previous;
        Hands.Apply(_state, magazine);
        if (magazine.Pointer != previous?.Pointer)
        {
            Hands.ShowMagazine();
            Hands.ShowPatron(CreateChargeAmmo(magazine, message));
        }
    }

    public override void Spawn(float animationSpeed, Il2CppSystem.Action callback)
    {
        _onSpawned = callback;
        FirearmsAnimator.SetPointOfViewOnSpawn(EPointOfView.ThirdPerson);
        Hands.Reset();
        Hands.Apply(_state, Hands.Magazine);
        Hands.Show(animationSpeed);
    }

    public override void Drop(float animationSpeed, Il2CppSystem.Action callback, bool fastDrop, Item nextControllerItem = null)
    {
        Destroyed = true;
        if (_isHidden)
        {
            callback?.Invoke();
            return;
        }

        FinishSpawn();
        _onHidden += callback;
        Hands.Apply(_state with { Active = false, Break = true }, Hands.Magazine);
        FirearmsAnimator.SetAnimationSpeed(animationSpeed);
        Hands.Hide();
    }

    public override void FastForwardCurrentState()
    {
        FinishSpawn();
        FinishHide();
    }

    public override void IEventsConsumerOnWeapIn()
    {
        FinishSpawn();
    }

    public override void IEventsConsumerOnWeapOut()
    {
        FinishHide();
    }

    public override bool CanChangeCompassState(bool newState)
    {
        return false;
    }

    public override void OnCanUsePropChanged(bool canUse) { }

    public override void SetCompassState(bool active) { }

    private static Player.AbstractHandsController CreateInstance(ObservedPlayer player, MagazineChargeCommandMessage message)
    {
        var controller = Create<ObservedPlayerMagazineChargeHandsController>(player);
        controller.ExecuteMessage(message);
        return controller;
    }

    private static Magazine ResolveMagazine(Player player, MagazineChargeCommandMessage message)
    {
        var found = player.FindItemById(message.MagazineId, false, false);
        return found.Succeeded ? found.Value.TryCast<Magazine>() : null;
    }

    private static Item CreateChargeAmmo(Magazine magazine, MagazineChargeCommandMessage message)
    {
        return message.IsUnload
            ? magazine.Cartridges.Last
            : Singleton<ItemFactory>.Instance.CreateItem(MongoID.Generate(), message.AmmoTemplateId, null);
    }

    private void FinishSpawn()
    {
        if (_onSpawned == null)
        {
            return;
        }

        Hands.OnShown();
        var onSpawned = _onSpawned;
        _onSpawned = null;
        onSpawned.Invoke();
    }

    private void FinishHide()
    {
        if (_onHidden == null)
        {
            return;
        }

        _isHidden = true;
        Hands.Reset();
        Hands.Clear();
        var onHidden = _onHidden;
        _onHidden = null;
        onHidden.Invoke();
    }
}
