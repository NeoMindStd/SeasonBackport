using Comfort.Common;
using Diz.Resources;
using EFT;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Custom.Utils;
using SPTushonka.SeasonBackport.Json;
using UnityEngine;

namespace SPTushonka.SeasonBackport.MagazineCharge;

public static class MagazineAnimations
{
    public const string ContainerPath = "assets/content/weapons/usable_items/item_magazines/item_magazines_stanag_container.bundle";

    private const string EmptyHandsPath = "assets/content/weapons/empty hands/weapon_empty_hands_container.bundle";
    private const string IndexField = "MagChargingAnimationIndex";
    private const string OffsetField = "MagChargingHandsOffset";
    private const string RotationField = "MagChargingHandsRotationOffset";
    private const string EliteMinFactorField = "EliteLoadMagazineMinFactor";

    internal static bool IsLoaded
    {
        get { return Singleton<IEasyAssets>.Instance.IsAssetLoaded(ContainerPath); }
    }

    internal static float EliteMinFactor
    {
        get { return ExtraFields.Read<float>(Singleton<GlobalConfiguration>.Instance, EliteMinFactorField); }
    }

    internal static bool Enable()
    {
        if (!BundleManager.Bundles.ContainsKey(ContainerPath))
        {
            return false;
        }

        ExtraFields.Watch<MagazineTemplate>(IndexField, OffsetField, RotationField);
        ExtraFields.Watch<GlobalConfiguration>(EliteMinFactorField);
        PreloadContainer();
        return true;
    }

    /// <summary>
    ///     Finds the hand movement of a magazine
    /// </summary>
    /// <param name="magazine">Magazine to look up</param>
    /// <returns>Number of the movement and its sounds, 0 when the server sent none</returns>
    public static int GetIndex(Magazine magazine)
    {
        return ExtraFields.Read<int>(magazine.Template, IndexField);
    }

    internal static Vector3 GetOffset(Magazine magazine)
    {
        return ReadVector(magazine, OffsetField);
    }

    internal static Vector3 GetRotation(Magazine magazine)
    {
        return ReadVector(magazine, RotationField);
    }

    internal static void RegisterContainer()
    {
        var types = Singleton<ItemFactory>.Instance.ItemTemplates._typesDictionary;
        if (!types.ContainsKey(ContainerPath))
        {
            types[ContainerPath] = types[EmptyHandsPath];
        }
    }

    private static void PreloadContainer()
    {
        // The list is still empty until the class initializer has run
        IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore.GetNativeClassPointer(typeof(InGameBundles)));

        var preloaded = InGameBundles.BUNDLES_TO_PRELOAD;
        var extended = new Il2CppStringArray(preloaded.Length + 1);
        for (var i = 0; i < preloaded.Length; i++)
        {
            extended[i] = preloaded[i];
        }

        extended[preloaded.Length] = ContainerPath;
        InGameBundles.BUNDLES_TO_PRELOAD = extended;
    }

    private static Vector3 ReadVector(Magazine magazine, string field)
    {
        var axes = ExtraFields.Read<Axes>(magazine.Template, field);
        return axes == null ? Vector3.zero : new Vector3(axes.X, axes.Y, axes.Z);
    }

    private sealed record Axes(float X, float Y, float Z);
}
