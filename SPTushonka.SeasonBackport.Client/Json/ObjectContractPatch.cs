using System.Reflection;
using HarmonyLib;
using Newtonsoft.Json.Serialization;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Json;

public class ObjectContractPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DefaultContractResolver), nameof(DefaultContractResolver.CreateObjectContract));
    }

    [PatchPostfix]
    public static void PatchPostfix(Il2CppSystem.Type objectType, JsonObjectContract __result)
    {
        ExtraFields.Watch(objectType, __result);
    }
}
