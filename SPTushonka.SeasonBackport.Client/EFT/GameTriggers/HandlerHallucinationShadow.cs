using System;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace EFT.GameTriggers;

public sealed class HandlerHallucinationShadow(IntPtr pointer) : HandlerHallucinationAnimatedObject(pointer)
{
    internal bool _useLight = true;
    internal GameObject _lightSource;

    [HideFromIl2Cpp]
    protected override void SetVisible(bool isVisible)
    {
        base.SetVisible(isVisible);
        if (_lightSource != null)
        {
            _lightSource.SetActive(isVisible && _useLight);
        }
    }
}
