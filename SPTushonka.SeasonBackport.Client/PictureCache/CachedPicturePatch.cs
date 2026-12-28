using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;
using UnityEngine;
using TextureTask = Il2CppSystem.Threading.Tasks.Task<UnityEngine.Texture2D>;

namespace SPTushonka.SeasonBackport.PictureCache;

public class CachedPicturePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ClientBackendSession), nameof(ClientBackendSession.LoadTextureWithCache));
    }

    [PatchPostfix]
    public static void PatchPostfix(ClientBackendSession __instance, string __0, string __1, ref TextureTask __result)
    {
        if (__result.IsCompleted)
        {
            return;
        }

        var path = Application.temporaryCachePath + __1;
        if (File.Exists(path))
        {
            __result = Load(__instance, __0, __1, path, __result.AsManaged()).ToIl2Cpp();
        }
    }

    private static async Task<Texture2D> Load(ClientBackendSession session, string baseUrl, string url, string path, Task<Texture2D> cached)
    {
        var texture = await cached;
        if (texture != null)
        {
            return texture;
        }

        Debug.LogWarning($"Can't load texture from cache, reloading from backend: {url}");
        File.Delete(path);
        return await session.LoadTextureWithCache(baseUrl, url).AsManaged();
    }
}
