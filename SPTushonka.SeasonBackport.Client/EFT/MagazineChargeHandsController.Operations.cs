using System;
using Il2CppInterop.Runtime.Injection;

namespace EFT;

internal sealed partial class MagazineChargeHandsController
{
    internal abstract class MagazineChargeOperation : Player.ObjectInHandsOperation
    {
        protected readonly MagazineChargeHandsController Controller;

        protected MagazineChargeOperation(IntPtr pointer)
            : base(pointer) { }

        protected MagazineChargeOperation(IntPtr pointer, MagazineChargeHandsController controller)
            : base(pointer)
        {
            ClassInjector.DerivedConstructorBody(this);
            ClassInjector.InvokeBaseConstructor<Player.ObjectInHandsOperation>(this, controller);
            Controller = controller;
        }

        protected Player Player => Controller._player;

        public virtual void HideWeaponComplete()
        {
            ProhibitedCall();
        }

        public virtual void WeaponAppeared()
        {
            ProhibitedCall();
        }

        public virtual void HideWeapon(Il2CppSystem.Action onHidden)
        {
            ProhibitedCall();
        }

        public virtual void FastForward() { }

        public virtual void SetInventoryOpened(bool opened)
        {
            Controller.FirearmsAnimator.SetInventory(opened);
        }
    }

    internal sealed class SpawnOperation : MagazineChargeOperation
    {
        private Il2CppSystem.Action _hideAction;
        private bool _hideAfterSpawn;
        private Il2CppSystem.Action _onWeaponAppear;

        public SpawnOperation(IntPtr pointer)
            : base(pointer) { }

        public SpawnOperation(MagazineChargeHandsController controller)
            : base(ClassInjector.DerivedConstructorPointer<SpawnOperation>(), controller) { }

        public void Start(Il2CppSystem.Action callback)
        {
            _onWeaponAppear = callback;
            _hideAfterSpawn = false;
            Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.WEAPON_SIZE_MODIFIER_PARAM_HASH, 1f);
            Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
            base.Start();
            Controller._weaponAppeared = false;
            Controller._weaponHidden = false;
            Controller._spawnCompleted = false;
            Controller.ResetAnimator();
            Controller.ApplyAnimation();
            Controller.FirearmsAnimator.SetActiveParam(true, true);
        }

        public override void WeaponAppeared()
        {
            if (State == Player.EOperationState.Finished)
            {
                return;
            }

            Controller.SetupProp();
            State = Player.EOperationState.Finished;
            Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
            var onWeaponAppear = _onWeaponAppear;
            _onWeaponAppear = null;
            onWeaponAppear?.Invoke();
            Controller._spawnCompleted = true;
            if (!_hideAfterSpawn && !Controller._finished)
            {
                Controller.InitiateOperation<ChargeOperation>().Start();
                return;
            }

            Controller.InitiateOperation<RemoveMagazineOperation>().Start(_hideAction);
            Controller.TryRestoreAfterFinish();
        }

        public override void HideWeapon(Il2CppSystem.Action onHidden)
        {
            _hideAction = onHidden;
            _hideAfterSpawn = true;
            WeaponAppeared();
        }

        public override void HideWeaponComplete()
        {
            Controller._weaponHidden = true;
            _hideAfterSpawn = true;
            WeaponAppeared();
        }

        public override void Update(float deltaTime)
        {
            if (IsOutdate())
            {
                FastForward();
            }
        }

        public override void FastForward()
        {
            if (State != Player.EOperationState.Finished)
            {
                WeaponAppeared();
            }
        }

        public override void Reset()
        {
            _onWeaponAppear = null;
            _hideAction = null;
            _hideAfterSpawn = false;
            base.Reset();
        }

        public override void SetLeftStanceAnimOnStartOperation()
        {
            Player.MovementContext.LeftStanceController.DisableLeftStanceAnimFromHandsAction();
        }
    }

    internal sealed class ChargeOperation : MagazineChargeOperation
    {
        public ChargeOperation(IntPtr pointer)
            : base(pointer) { }

        public ChargeOperation(MagazineChargeHandsController controller)
            : base(ClassInjector.DerivedConstructorPointer<ChargeOperation>(), controller) { }

        public new void Start()
        {
            if (Controller._finished)
            {
                return;
            }

            base.Start();
            if (Player.IsInventoryOpened)
            {
                Controller.SetInventoryOpened(true);
            }

            Controller.BeginSession();
        }

        public override void WeaponAppeared()
        {
            Controller._weaponHidden = false;
            Controller.SignalReady();
        }

        public override void HideWeaponComplete()
        {
            Controller._weaponHidden = true;
        }

        public override void HideWeapon(Il2CppSystem.Action onHidden)
        {
            State = Player.EOperationState.Finished;
            Controller.InitiateOperation<RemoveMagazineOperation>().Start(onHidden);
        }

        public override double GetMaxOperationDuration()
        {
            return 300;
        }
    }

    internal sealed class RemoveMagazineOperation : MagazineChargeOperation
    {
        private const double MAX_HIDE_DURATION = 3;

        private Il2CppSystem.Action _onHiddenCallback;

        public RemoveMagazineOperation(IntPtr pointer)
            : base(pointer) { }

        public RemoveMagazineOperation(MagazineChargeHandsController controller)
            : base(ClassInjector.DerivedConstructorPointer<RemoveMagazineOperation>(), controller) { }

        public void Start(Il2CppSystem.Action onHidden)
        {
            _onHiddenCallback = onHidden;
            base.Start();
            Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
            Controller.StartHideAnimation();
            if (!Controller._weaponAppeared || Controller._weaponHidden)
            {
                HideWeaponComplete();
            }
        }

        public override void HideWeaponComplete()
        {
            if (State == Player.EOperationState.Finished)
            {
                return;
            }

            State = Player.EOperationState.Finished;
            Controller.ResetAnimator();
            Controller.Hands.Clear();
            if (Controller._ammo != null)
            {
                Player.BeginRemoveFromHands(Controller._ammo).Confirm(true);
            }

            var onHidden = _onHiddenCallback;
            _onHiddenCallback = null;
            onHidden?.Invoke();
        }

        public override void HideWeapon(Il2CppSystem.Action onHidden)
        {
            if (State == Player.EOperationState.Finished)
            {
                onHidden?.Invoke();
            }
            else
            {
                _onHiddenCallback += onHidden;
            }
        }

        public override void Update(float deltaTime)
        {
            if (IsOutdate())
            {
                FastForward();
            }
        }

        public override void FastForward()
        {
            if (State != Player.EOperationState.Finished)
            {
                HideWeaponComplete();
            }
        }

        public override double GetMaxOperationDuration()
        {
            return MAX_HIDE_DURATION;
        }

        public override void Reset()
        {
            _onHiddenCallback = null;
            base.Reset();
        }
    }
}
