using System;
using System.Collections.Generic;
using System.Reflection;
using AnimationEventSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using ConsumerList = Il2CppSystem.Collections.Generic.List<IEventsConsumer>;

namespace SPTushonka.SeasonBackport.AnimationEvents.Patches;

public class AnimatorEventHandlerPatch : ModulePatch
{
    private static readonly Stack<ConsumerList> SingleConsumers = [];

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(AnimationControllerEventsTable),
            nameof(AnimationControllerEventsTable.AnimatorEventHandler),
            [typeof(ConsumerList), typeof(int), typeof(AnimationEventParameter)]
        );
    }

    /// <summary>
    ///     An event can remove several consumers at once, which put the game's own loops past the end of the list
    /// </summary>
    [PatchPrefix]
    public static bool PatchPrefix(ConsumerList __0, int __1, AnimationEventParameter __2)
    {
        if (__0 == null || __0.Count < 2)
        {
            return true;
        }

        if (!SingleConsumers.TryPop(out var single))
        {
            single = new ConsumerList();
        }

        try
        {
            for (var i = __0.Count - 1; i >= 0; i = Math.Min(i, __0.Count) - 1)
            {
                single.Clear();
                single.Add(__0[i]);
                AnimationControllerEventsTable.AnimatorEventHandler(single, __1, __2);
            }
        }
        finally
        {
            single.Clear();
            SingleConsumers.Push(single);
        }

        return false;
    }
}
