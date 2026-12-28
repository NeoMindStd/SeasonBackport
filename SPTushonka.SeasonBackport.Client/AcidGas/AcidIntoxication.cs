using System;
using EFT;
using EFT.HealthSystem;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.ItemMenu;

namespace SPTushonka.SeasonBackport.AcidGas;

/// <summary>
///     Type of the gas effect in the health panels. The game looks up the icon by this type
/// </summary>
public class AcidIntoxication(IntPtr pointer) : Il2CppSystem.Object(pointer)
{
    private const string NameKey = "AcidIntoxication";

    internal static EffectDescription Describe()
    {
        if (!ClassInjector.IsTypeRegisteredInIl2Cpp<AcidIntoxication>())
        {
            ClassInjector.RegisterTypeInIl2Cpp<AcidIntoxication>();
        }

        var type = Il2CppType.Of<AcidIntoxication>();
        var icons = EFTHardSettings.Instance.StaticIcons.EffectIcons.EffectIcons;
        if (!icons.ContainsKey(type))
        {
            icons.Add(type, EmbeddedSprites.Get("AcidGas.AcidIntoxication"));
        }

        var buffs = new Il2CppSystem.Collections.Generic.List<SimpleBuffDescription>();
        buffs.Add(new SimpleBuffDescription(NameKey.Localized()));
        return new EffectDescription(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EffectDescription>.NativeClassPtr))
        {
            Type = type,
            Buffs = buffs,
            EffectState = (Func<EEffectState>)(() => EEffectState.Started),
        };
    }
}
