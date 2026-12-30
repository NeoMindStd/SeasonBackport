using System;
using BepInEx.Logging;
using DG.Tweening;
using SPTushonka.SeasonBackport.Screens.Video;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace EFT.Hideout;

internal sealed class GameModeLoadingScreen
{
    private const int VideoSize = 320;
    private const float BackgroundFadeDuration = 0.5f;
    private const float LogoFadeDuration = 0.4f;
    private const float FadeOverlap = 0.1f;

    private readonly PveGameModeLoadingScreen _screen;
    private readonly ManualLogSource _logger;
    private readonly CanvasGroup _background;
    private readonly CanvasGroup _logoGroup;
    private readonly VideoPlayer _videoPlayer;

    private Tween _backgroundTween;
    private Tween _logoTween;

    public GameModeLoadingScreen(PveGameModeLoadingScreen screen, ManualLogSource logger)
    {
        _screen = screen;
        _logger = logger;
        _background = screen.gameObject.GetOrAddComponent<CanvasGroup>();

        var logo = new GameObject("GameModeVideo");
        logo.SetActive(false);

        var rect = logo.AddComponent<RectTransform>();
        rect.SetParent(screen._logoGroup.transform.parent, false);
        rect.sizeDelta = new Vector2(VideoSize, VideoSize);

        var texture = new RenderTexture(VideoSize, VideoSize, 0, RenderTextureFormat.ARGB32);
        var image = logo.AddComponent<RawImage>();
        image.texture = texture;
        image.raycastTarget = false;

        _logoGroup = logo.AddComponent<CanvasGroup>();
        _videoPlayer = logo.AddComponent<VideoPlayer>();
        _videoPlayer.playOnAwake = false;
        _videoPlayer.source = VideoSource.Url;
        _videoPlayer.isLooping = true;
        _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
        _videoPlayer.targetTexture = texture;
        _videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
        _videoPlayer.add_frameReady(new Action<VideoPlayer, long>(HandleFirstFrameReady));
        _videoPlayer.add_errorReceived(new Action<VideoPlayer, string>(HandleVideoError));
    }

    public bool IsShown { get; private set; }

    public static string GetVideoPath(EGameMode mode)
    {
        var name = mode switch
        {
            EGameMode.Regular => "PvP",
            EGameMode.Pve => "PvE",
            EGameMode.PvpSeason => "Season_2",
            _ => null,
        };

        return name == null ? null : VideoFiles.FindUrl($"Video/GameModeLoading/{name}.webm");
    }

    public void Show(string videoPath)
    {
        KillTweens();
        IsShown = true;
        _screen.ShowGameObject(true);
        _screen._logoGroup.gameObject.SetActive(false);
        _logoGroup.gameObject.SetActive(true);
        _logoGroup.alpha = 0f;
        _background.alpha = 0f;
        _backgroundTween = _background.DOFade(1f, BackgroundFadeDuration).SetEase(Ease.InOutSine);
        PlayVideo(videoPath);
    }

    public void LoadComplete()
    {
        KillTweens();
        _videoPlayer.sendFrameReadyEvents = false;
        _logoTween = _logoGroup.DOFade(0f, LogoFadeDuration).SetEase(Ease.InOutSine);
        _backgroundTween = _background
            .DOFade(0f, BackgroundFadeDuration)
            .SetDelay(LogoFadeDuration - FadeOverlap)
            .SetEase(Ease.InOutSine)
            .OnComplete(new Action(Close));
    }

    private void Close()
    {
        KillTweens();
        _videoPlayer.Stop();
        _logoGroup.gameObject.SetActive(false);
        _screen._logoGroup.gameObject.SetActive(true);
        IsShown = false;
        _screen.Close();
    }

    private void KillTweens()
    {
        _backgroundTween?.Kill();
        _logoTween?.Kill();
        _backgroundTween = null;
        _logoTween = null;
    }

    private void PlayVideo(string path)
    {
        Clear(_videoPlayer.targetTexture);
        _videoPlayer.Stop();
        _videoPlayer.sendFrameReadyEvents = true;
        _videoPlayer.url = path;
        _videoPlayer.Play();
    }

    private void HandleFirstFrameReady(VideoPlayer player, long frame)
    {
        player.sendFrameReadyEvents = false;

        // A finished tween no longer knows its elapsed time
        var elapsed = _backgroundTween.active ? _backgroundTween.Elapsed() : BackgroundFadeDuration;
        var delay = Math.Max(0f, BackgroundFadeDuration - elapsed - FadeOverlap);
        _logoTween = _logoGroup.DOFade(1f, LogoFadeDuration).SetDelay(delay).SetEase(Ease.InOutSine);
    }

    private void HandleVideoError(VideoPlayer player, string message)
    {
        _logger.LogError($"Game mode loading video failed: {player.url}, {message}");
    }

    private static void Clear(RenderTexture texture)
    {
        var active = RenderTexture.active;
        RenderTexture.active = texture;
        GL.Clear(false, true, Color.clear);
        RenderTexture.active = active;
    }
}
