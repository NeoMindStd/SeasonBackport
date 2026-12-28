using System;
using EFT.PlayerIcons;
using SPTushonka.Reflection.Il2Cpp;
using Task = System.Threading.Tasks.Task;

namespace SPTushonka.SeasonBackport.PlayerPictures;

internal static class PictureQueue
{
    private static IntPtr _current;

    public static void Start(PlayerIconRequest request)
    {
        _current = request.Pointer;
    }

    public static void End()
    {
        _current = IntPtr.Zero;
    }

    public static async Task FreeAfterError(PlayerIconCreator creator, PlayerIconRequest request, Il2CppSystem.Threading.Tasks.Task render)
    {
        try
        {
            await render.AsManaged();
        }
        catch (Exception)
        {
            if (_current == request.Pointer)
            {
                Free(creator);
            }
        }
    }

    private static void Free(PlayerIconCreator creator)
    {
        End();
        try
        {
            creator._modelView.DisposeBody();
        }
        finally
        {
            creator._containerIsBusy = false;
            creator._graphicsSettings.Restore();
        }
    }
}
