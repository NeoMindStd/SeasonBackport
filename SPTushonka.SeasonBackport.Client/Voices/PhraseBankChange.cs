using System.Collections.Generic;

namespace SPTushonka.SeasonBackport.Voices;

/// <param name="Masks">The situations a clip fits, by its place in the bank</param>
/// <param name="IgnoreTags">Whether the bank plays its clips in every situation</param>
public sealed record PhraseBankChange(Dictionary<int, int> Masks, bool? IgnoreTags)
{
    public void Apply(TagBank bank)
    {
        if (IgnoreTags.HasValue)
        {
            bank.IgnoreTags = IgnoreTags.Value;
        }

        if (Masks == null)
        {
            return;
        }

        foreach (var (clip, mask) in Masks)
        {
            bank.Clips[clip].Mask = mask;
        }
    }
}
