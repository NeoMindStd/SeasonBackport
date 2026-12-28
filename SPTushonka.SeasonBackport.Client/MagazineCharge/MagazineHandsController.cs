using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppInterop.Runtime.Attributes;

namespace SPTushonka.SeasonBackport.MagazineCharge;

/// <summary>
///     Hands controller for <see cref="MagazineHands" />. It holds no item and has none of the operations of its base
/// </summary>
public class MagazineHandsController(IntPtr pointer) : Player.QuickUseItemController(pointer)
{
    private static int _count;

    private bool _isInventoryOpened;

    /// <summary>
    ///     False when the server sent no animations for the hands. They can not be created then
    /// </summary>
    public static bool IsAvailable
    {
        get { return MagazineAnimations.IsLoaded; }
    }

    public static bool IsInUse
    {
        get { return _count > 0; }
    }

    [HideFromIl2Cpp]
    protected MagazineHands Hands { get; private set; }

    protected static T Create<T>(Player player)
        where T : MagazineHandsController
    {
        MagazineAnimations.RegisterContainer();
        var template = new EmptyHandsTemplate { Prefab = new ResourceKey { path = MagazineAnimations.ContainerPath } };
        var item = new EmptyHands(MongoID.Generate().ToString(), template);
        var controller = CreateItemHandsController<T>(player, item);
        controller.Hands = new MagazineHands(player, controller);
        _count++;
        return controller;
    }

    public override void Destroy()
    {
        if (Hands != null)
        {
            _count--;
        }

        Hands?.Clear();
        Hands?.Reset();
        base.Destroy();
        Hands = null;
    }

    public override void FastForwardCurrentOutdatedState() { }

    public override void SetInventoryOpened(bool opened)
    {
        _isInventoryOpened = opened;
        FirearmsAnimator.SetInventory(opened);
        _player.CurrentManagedState?.OnInventory(opened);
    }

    public override bool IsInventoryOpen()
    {
        return _isInventoryOpened;
    }

    public override void ManualUpdate(float deltaTime) { }

    public override void OnPlayerDead() { }

    public override void SetOnUsedCallback(Callback<IQuickUseItem> callback) { }

    public override Callback<IQuickUseItem> GetOnUsedCallback()
    {
        return null;
    }

    public override bool CanExecute(IInventoryOperation operation)
    {
        return true;
    }

    public override void Execute(IInventoryOperation operation, Callback callback)
    {
        callback.Succeed();
    }

    public override bool CanRemove()
    {
        return true;
    }

    public override bool CanInteract()
    {
        return false;
    }

    public override void ShowGesture(EInteraction gesture) { }

    public override void Pickup(bool p) { }

    public override void Loot(bool p) { }

    public override void Interact(bool isInteracting, int actionIndex) { }

    public override void IEventsConsumerOnFiringBullet() { }

    public override void IEventsConsumerOnShowAmmo(bool BoolParam)
    {
        Hands?.SetPatronVisible(BoolParam);
    }

    public override void IEventsConsumerOnSound(string StringParam)
    {
        Hands?.PlaySound(StringParam);
    }
}
