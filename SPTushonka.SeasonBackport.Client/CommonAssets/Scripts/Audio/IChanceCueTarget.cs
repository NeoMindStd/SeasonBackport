namespace CommonAssets.Scripts.Audio;

internal interface IChanceCueTarget
{
    bool TryPlayCue(int activations, float volume, out float duration);
}
