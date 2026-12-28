using EFT;
using EFT.InventoryLogic;

namespace SPTushonka.SeasonBackport.MagazineCharge;

/// <summary>
///     Hands with a magazine and a round. They belong to a hands controller, which passes its animation events on
/// </summary>
public sealed class MagazineHands
{
    private readonly Player _player;
    private readonly FirearmsAnimator _hands;
    private readonly MagazineChargeAnimation _animation;
    private readonly MagazineChargeVisuals _visuals;
    private readonly MagazineChargeSoundPlayer _sound;

    internal MagazineHands(Player player, Player.QuickUseItemController controller)
    {
        _player = player;
        var model = controller._controllerObject;
        var prefab = model.GetComponentInChildren<WeaponPrefab>();
        model.transform.SetParent(player.PlayerBones.WeaponRoot.Original.parent, true);
        player.MovementContext.SetBlindFire(0);
        player.RemoveLeftHandItem(2.5f);

        var weaponAnimation = player.ProceduralWeaponAnimation;
        weaponAnimation.ClearPreviousWeapon();
        weaponAnimation.BlindfireBlender.Target = 0f;
        weaponAnimation.InitTransforms(controller.HandsHierarchy);
        prefab.ObjectInHands.AfterGetFromPoolInit(weaponAnimation, null, player.IsYourPlayer);

        _hands = prefab.FirearmsAnimator;
        controller._objectInHandsAnimator = _hands;
        _hands.AddEventsConsumer(controller);
        controller.CompositeDisposable.AddDisposable((Il2CppSystem.Action)(() => _hands.RemoveEventsConsumer(controller)));
        player.HandsAnimator = _hands;

        var sounds = model.GetComponent<BaseSoundPlayer>();
        if (sounds != null)
        {
            sounds.Init(controller, player.PlayerBones.WeaponRoot, player);
            _sound = new MagazineChargeSoundPlayer(sounds, _hands.Animator);
        }

        _animation = new MagazineChargeAnimation(_hands, _sound);
        _visuals = new MagazineChargeVisuals(player, controller.HandsHierarchy.Self);
    }

    public Magazine Magazine { get; private set; }

    public void Show(float animationSpeed)
    {
        _player.BodyAnimatorCommon.SetFloat(PlayerAnimator.WEAPON_SIZE_MODIFIER_PARAM_HASH, 1f);
        _player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
        _hands.SetAnimationSpeed(animationSpeed);
        _hands.SetActiveParam(true);
    }

    public void OnShown()
    {
        _player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
    }

    public void Hide()
    {
        _player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
        _hands.SetActiveParam(false);
    }

    public void Apply(MagazineChargeState state, Magazine magazine)
    {
        Magazine = magazine;
        _animation.Apply(state, magazine);
    }

    public void ShowMagazine()
    {
        _visuals.ShowMagazine(Magazine);
    }

    public void HideMagazine()
    {
        _visuals.HideMagazine();
    }

    public void ShowPatron(Item ammo)
    {
        _visuals.ShowPatron(ammo);
    }

    public void SetPatronVisible(bool isVisible)
    {
        _visuals.SetPatronVisible(isVisible);
    }

    public void PlaySound(string sound)
    {
        _sound?.HandleSound(sound);
    }

    public void Reset()
    {
        _animation.Reset();
    }

    public void Clear()
    {
        _visuals.Clear();
    }
}
