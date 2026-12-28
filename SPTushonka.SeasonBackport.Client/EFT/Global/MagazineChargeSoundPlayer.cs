using EFT;

internal sealed class MagazineChargeSoundPlayer(BaseSoundPlayer sounds, IAnimator animator) : IMagazineChargeSound
{
    private const float CycleStartTime = 0.1f;
    private const float CycleEndTime = 0.9f;
    private const string LoadEventName = "SndMagLoad";
    private const string UnloadEventName = "SndMagUnload";

    private int _charge = -1;

    public void SetMagazineCharge(int animationIndex)
    {
        _charge = animationIndex;
    }

    public void ClearMagazineCharge()
    {
        _charge = -1;
    }

    public void HandleSound(string sound)
    {
        if (_charge >= 0 && IsChargeTimeAccepted(sound))
        {
            sounds.SoundEventHandler(sound + _charge);
        }
    }

    private bool IsChargeTimeAccepted(string sound)
    {
        var time = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
        return sound switch
        {
            LoadEventName => time > CycleStartTime && time < CycleEndTime,
            UnloadEventName => time <= CycleStartTime,
            _ => false,
        };
    }
}
