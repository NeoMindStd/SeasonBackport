using System.Runtime.InteropServices;
using BepInEx.Logging;
using EFT;
using EFT.BodyHitReactions;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.BodyHitReactions.Patches;

namespace SPTushonka.SeasonBackport.BodyHitReactions;

internal static class BodyHitReactionsFeature
{
    public static ManualLogSource Log { get; private set; }

    public static void Enable(ManualLogSource log)
    {
        Log = log;
        RegisterBundleClasses();
        ClassInjector.RegisterTypeInIl2Cpp<HitReactionsRaid>();
        BodyHitReactionsConfig.Watch();
        new BotCreationPatch().Enable();
        new BodyHitPatch().Enable();
        new CorpsePatch().Enable();
        new PlayerBodyDisposePatch().Enable();
    }

    private static void RegisterBundleClasses()
    {
        ClassInjector.RegisterTypeInIl2Cpp<BodyHitEffectVfxPart>();

        // The engine only fills serialized classes of assemblies that it knows. The image is the first field of a class
        var gameImage = IL2CPP.il2cpp_class_get_image(Il2CppClassPointerStore<PlayerBody>.NativeClassPtr);
        Marshal.WriteIntPtr(Il2CppClassPointerStore<BodyHitEffectVfxPart>.NativeClassPtr, gameImage);
        ClassInjector.RegisterTypeInIl2Cpp<BodyHitEffectVfx>();
        ClassInjector.RegisterTypeInIl2Cpp<BodyHitEffectPreset>();
        ClassInjector.RegisterTypeInIl2Cpp<BodyHitReaction>();
        ClassInjector.RegisterTypeInIl2Cpp<BodyHitEffect>();
    }
}
