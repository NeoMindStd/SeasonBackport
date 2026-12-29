using System;
using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;
using Rounds = Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<AmmoActivenessData>;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class MagazineRoundsStartPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SpringMagazineVisual), nameof(SpringMagazineVisual.InitializeVisualOnStart));
    }

    [PatchPrefix]
    public static void Prefix(SpringMagazineVisual __instance)
    {
        SortById(__instance._cartridgesTransforms);
        MagazineRoundsPatch.SetShownCount(__instance);
    }

    private static void SortById(Rounds slots)
    {
        for (var i = 1; i < slots.Length; i++)
        {
            var slot = slots[i];
            var position = i;
            while (position > 0 && slots[position - 1].Id > slot.Id)
            {
                slots[position] = slots[position - 1];
                position--;
            }

            slots[position] = slot;
        }
    }
}

internal class MagazineRoundsPatch : ModulePatch
{
    private static readonly Dictionary<IntPtr, int> _shownCounts = [];

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MagazineInHandsVisualController), nameof(MagazineInHandsVisualController.Update));
    }

    [PatchPrefix]
    public static void Prefix(MagazineInHandsVisualController __instance)
    {
        if (Time.frameCount % 2 != 0)
        {
            return;
        }

        var visual = __instance._magazineInHandsVisual;
        var magazine = visual?._magazine;
        if (magazine == null || !_shownCounts.TryGetValue(visual.Pointer, out var shown))
        {
            return;
        }

        var count = magazine.Count;
        if (count == shown)
        {
            return;
        }

        _shownCounts[visual.Pointer] = count;
        var spring = visual.TryCast<SpringMagazineVisual>();
        if (count > shown)
        {
            AddRounds(spring, shown, count);
        }
        else
        {
            RemoveRounds(spring, shown, count);
        }
    }

    internal static void SetShownCount(SpringMagazineVisual visual)
    {
        _shownCounts[visual.Pointer] = visual._magazine.Count;
    }

    private static void AddRounds(SpringMagazineVisual visual, int shown, int count)
    {
        var slots = visual._cartridgesTransforms;
        var rounds = visual._ammoPoolObjects;
        var visible = Math.Min(count, slots.Length);
        for (var i = shown; i < visible; i++)
        {
            slots[i].SetActive(true);
        }

        var added = Math.Min(count - shown, visible);
        for (var i = 0; i < added; i++)
        {
            rounds.Insert(i, CreateRound(visual, i, count));
        }

        while (rounds.Count > visible)
        {
            ReturnRound(rounds, rounds.Count - 1);
        }

        for (var i = added; i < rounds.Count; i++)
        {
            Place(rounds[i].transform, slots[i]);
        }
    }

    private static void RemoveRounds(SpringMagazineVisual visual, int shown, int count)
    {
        var slots = visual._cartridgesTransforms;
        var rounds = visual._ammoPoolObjects;
        for (var i = Math.Min(shown - count, rounds.Count); i > 0; i--)
        {
            ReturnRound(rounds, 0);
        }

        var visible = Math.Min(count, slots.Length);
        for (var i = 0; i < visible; i++)
        {
            if (i < rounds.Count)
            {
                Place(rounds[i].transform, slots[i]);
            }
            else
            {
                rounds.Add(CreateRound(visual, i, count));
            }
        }

        for (var i = visible; i < Math.Min(shown, slots.Length); i++)
        {
            slots[i].SetActive(false);
        }
    }

    private static AmmoPoolObject CreateRound(SpringMagazineVisual visual, int index, int count)
    {
        var model = Singleton<ObjectsFactory>.Instance.CreateItem(visual._magazine.GetBulletAtPosition(count - index - 1), false);
        var round = model.GetComponent<AmmoPoolObject>();
        round.SetUsed(false);
        Place(model.transform, visual._cartridgesTransforms[index]);
        model.SetActive(true);
        return round;
    }

    private static void ReturnRound(Il2CppSystem.Collections.Generic.List<AmmoPoolObject> rounds, int index)
    {
        AssetPoolObject.ReturnToPool(rounds[index], true);
        rounds.RemoveAt(index);
    }

    private static void Place(Transform round, AmmoActivenessData slot)
    {
        round.SetParent(slot.Transform, false);
        round.localPosition = Vector3.zero;
        round.localRotation = Quaternion.Euler(90f, 0f, 0f);
    }
}
