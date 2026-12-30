using Comfort.Common;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.SeasonBackport.MagazineCharge;
using UnityEngine;

namespace EFT;

internal sealed class MagazineChargeVisuals
{
    private readonly Player _player;
    private readonly Transform _magPivot;
    private readonly Transform _patronPivot;
    private GameObject _magazineObject;
    private GameObject _patronObject;

    public MagazineChargeVisuals(Player player, Transform hands)
    {
        _player = player;
        _magPivot = TransformTools.FindTransformRecursive(hands, "magPivotPoint");
        // The magazine holds a bone with the same name, which this search finds after the one in the left hand
        var patrons = TransformTools.FindAllTransformsWithNameContains(hands, "patron_000", false, new Il2CppStringArray([]));
        if (patrons.Count > 0)
        {
            _patronPivot = patrons[0];
        }
    }

    public void ShowMagazine(Magazine magazine)
    {
        HideMagazine();
        if (_magPivot != null)
        {
            _magazineObject = CreateItem(magazine);
            Attach(_magazineObject, _magPivot, MagazineAnimations.GetOffset(magazine), MagazineAnimations.GetRotation(magazine));
        }
    }

    public void ShowPatron(Item ammo)
    {
        HidePatron();
        if (_patronPivot != null && ammo != null)
        {
            _patronObject = CreateItem(ammo);
            Attach(_patronObject, _patronPivot, Vector3.zero, Vector3.zero);
            SetPatronVisible(false);
        }
    }

    public void SetPatronVisible(bool isVisible)
    {
        if (_patronObject != null)
        {
            _patronObject.transform.localScale = isVisible ? Vector3.one : Vector3.zero;
        }
    }

    public void HideMagazine()
    {
        Return(ref _magazineObject);
    }

    public void HidePatron()
    {
        Return(ref _patronObject);
    }

    public void Clear()
    {
        HideMagazine();
        HidePatron();
    }

    private GameObject CreateItem(Item item)
    {
        return Singleton<ObjectsFactory>.Instance.CreateItem(item, Player.GetVisibleToCamera(_player), _player, true);
    }

    private static void Attach(GameObject model, Transform pivot, Vector3 offset, Vector3 rotation)
    {
        if (model == null)
        {
            return;
        }

        var transform = model.transform;
        transform.SetParent(pivot, false);
        transform.localPosition = offset;
        transform.localRotation = Quaternion.Euler(rotation.x + 90f, rotation.y, rotation.z);
        transform.localScale = Vector3.one;
        TransformTools.SetLayersRecursively(model, LayerMask.NameToLayer("Player"), new Il2CppStringArray(["Shells"]));
        model.SetActive(true);
    }

    private static void Return(ref GameObject model)
    {
        if (model != null)
        {
            model.transform.localScale = Vector3.one;
            AssetPoolObject.ReturnToPool(model);
        }

        model = null;
    }
}
