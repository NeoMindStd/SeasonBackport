using System;
using System.Collections.Generic;
using EFT.UI.WeaponModding;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ItemViews;

/// <summary>
///     Light beams and flares that are off while an item shows in a preview
/// </summary>
internal static class PreviewLightEffects
{
    private static readonly Dictionary<IntPtr, List<Behaviour>> _disabled = [];

    public static void Disable(WeaponPreview preview)
    {
        Disable<VolumetricLight>(preview);
        Disable<SingleFlareController>(preview);
    }

    public static void Restore(WeaponPreview preview)
    {
        if (!_disabled.Remove(preview.Pointer, out var effects))
        {
            return;
        }

        foreach (var effect in effects)
        {
            if (effect != null)
            {
                effect.enabled = true;
            }
        }
    }

    private static void Disable<T>(WeaponPreview preview)
        where T : Behaviour
    {
        foreach (var effect in preview._positionedObject.GetComponentsInChildren<T>(true))
        {
            if (!effect.enabled)
            {
                continue;
            }

            effect.enabled = false;
            if (!_disabled.TryGetValue(preview.Pointer, out var effects))
            {
                effects = [];
                _disabled.Add(preview.Pointer, effects);
            }

            effects.Add(effect);
        }
    }
}
