using EFT.InventoryLogic;
using SPTushonka.SeasonBackport.MagazineCharge;

namespace EFT;

internal sealed class MagazineChargeAnimation(FirearmsAnimator hands, IMagazineChargeSound sound)
{
    private const float LoadLoopDuration = 0.667f;
    private const float UnloadLoopDuration = 0.267f;

    private readonly IAnimator _animator = hands.Animator;
    private string _magazineId;

    public void Apply(MagazineChargeState state, Magazine magazine)
    {
        _animator.SetBool("CanLoad", state.Active && !state.IsUnload);
        _animator.SetBool("CanUnload", state.Active && state.IsUnload);
        _animator.SetFloat("MagLoadingIndex", state.IsUnload ? 1f : 0f);
        _animator.SetFloat("LoadSpeedMultiplier", GetSpeedMultiplier(state.IsUnload, state.RoundTime));
        _animator.SetBool("BreakAction", state.Break);

        var animationIndex = MagazineAnimations.GetIndex(magazine);
        _animator.SetFloat("MagChargingAnimationIndex", animationIndex);
        sound?.SetMagazineCharge(animationIndex);

        var isNext = _magazineId != null && _magazineId != state.MagazineId;
        _magazineId = state.MagazineId;
        if (isNext)
        {
            _animator.SetTrigger("LoadNext");
        }
    }

    public void Reset()
    {
        _magazineId = null;
        _animator.ResetTrigger("LoadNext");
        _animator.SetBool("CanLoad", false);
        _animator.SetBool("CanUnload", false);
        _animator.SetFloat("MagLoadingIndex", 0f);
        _animator.SetFloat("MagChargingAnimationIndex", 0f);
        _animator.SetFloat("LoadSpeedMultiplier", 1f);
        _animator.SetBool("BreakAction", false);
        sound?.ClearMagazineCharge();
    }

    private static float GetSpeedMultiplier(bool isUnload, float roundTime)
    {
        var duration = isUnload ? UnloadLoopDuration : LoadLoopDuration;
        return roundTime > 0f ? duration / roundTime : 1f;
    }
}
