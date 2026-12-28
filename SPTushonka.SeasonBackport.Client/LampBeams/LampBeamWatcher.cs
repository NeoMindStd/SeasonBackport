using System;
using System.Collections.Generic;
using EFT.Visual;
using UnityEngine;
using LightBeam = RenderStackStructure.VolumetricsStructure.VolumetricLight;

namespace SPTushonka.SeasonBackport.LampBeams;

/// <summary>
///     Hides the light beam of a lamp while the lamp is dark. The game only checks the brightness when the lamp is switched
/// </summary>
internal sealed class LampBeamWatcher(IntPtr pointer) : MonoBehaviour(pointer)
{
    private static readonly List<LampBeam> Beams = [];

    public static void Add(LightFlicker lamp)
    {
        var beam = lamp._light == null ? null : lamp._light.GetComponent<LightBeam>();
        if (beam != null)
        {
            Beams.Add(new LampBeam(lamp, beam));
        }
    }

    // The lamps flicker in Update. A patch on every lamp would cost more than this loop
    private void LateUpdate()
    {
        for (var i = Beams.Count - 1; i >= 0; i--)
        {
            if (Beams[i].IsDestroyed)
            {
                Beams.RemoveAt(i);
            }
            else
            {
                Beams[i].Update();
            }
        }
    }
}
