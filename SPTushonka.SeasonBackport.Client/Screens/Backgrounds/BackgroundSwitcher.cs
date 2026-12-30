using System;
using System.Threading.Tasks;
using EFT;
using EFT.UI;
using Il2CppSystem.Collections.Generic;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;
using CancellationTokenSource = Il2CppSystem.Threading.CancellationTokenSource;
using Object = UnityEngine.Object;

namespace SPTushonka.SeasonBackport.Screens.Backgrounds;

internal static class BackgroundSwitcher
{
    public static async Task Switch(EnvironmentUI ui, MenuBackground background)
    {
        var loading = ui._loadingEnvironmentUiType;
        if (ui._currentEnvironmentUiType == background.Type || (loading.HasValue && loading.Value == background.Type))
        {
            return;
        }

        var prefab = MenuBackgrounds.Scenes.Load<GameObject>(background.Prefab);
        if (prefab == null)
        {
            return;
        }

        CancelLoading(ui);
        var cancellation = new CancellationTokenSource();
        ui._environmentLoadCancellation = cancellation;
        ui._loadingEnvironmentUiType = background.Type;
        try
        {
            await Load(ui, prefab, background.Type, cancellation);
        }
        finally
        {
            if (ui._environmentLoadCancellation?.Pointer == cancellation.Pointer)
            {
                cancellation.Dispose();
                ui._environmentLoadCancellation = null;
                ui._loadingEnvironmentUiType = new Il2CppSystem.Nullable<EEnvironmentUIType>();
            }
        }
    }

    private static async Task Load(EnvironmentUI ui, GameObject prefab, EEnvironmentUIType type, CancellationTokenSource cancellation)
    {
        var root = Create(ui, prefab);
        try
        {
            await root.WarmupAsync(cancellation.Token).AsManaged();
        }
        catch (OperationCanceledException) { }

        if (cancellation.IsCancellationRequested)
        {
            Object.Destroy(root.gameObject);
            return;
        }

        Show(ui, root, type);
    }

    private static void CancelLoading(EnvironmentUI ui)
    {
        var loading = ui._environmentLoadCancellation;
        if (loading != null)
        {
            loading.Cancel();
            loading.Dispose();
        }
    }

    private static VideoEnvironmentUIRoot Create(EnvironmentUI ui, GameObject prefab)
    {
        var environment = Object.Instantiate(prefab);
        environment.name = prefab.name;
        environment.transform.SetParent(ui.transform, true);
        GameObjectExtensions.SetFlaresActive(environment, false);
        environment.SetActive(false);

        var root = environment.GetComponent<VideoEnvironmentUIRoot>();
        var events = ui._events;
        root.Init(
            ui._alignmentCamera,
            events == null ? null : events.Cast<IReadOnlyCollection<EEventType>>(),
            ui._isMainScreen,
            ui._gameMode
        );
        root.SetCameraActive(ui._lastVisibleStateCamera);
        return root;
    }

    private static void Show(EnvironmentUI ui, VideoEnvironmentUIRoot root, EEnvironmentUIType type)
    {
        var previous = ui._currentEnvironment;
        if (previous != null)
        {
            previous.SetCameraActive(false);
        }

        ui._currentEnvironment = root;
        ui.ShowEnvironment(ui._lastVisibleStateEnvironment);
        ui._environmentShading.SetDefaultShading(root.Shading);

        if (previous != null)
        {
            Object.Destroy(previous.gameObject);
        }

        ui._currentEnvironmentUiType = type;
        ui.SyncMenuEnvironmentAudio();
    }
}
