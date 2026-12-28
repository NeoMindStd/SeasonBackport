using System;
using DG.Tweening;
using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.MenuGlow;

internal static class GameModeGlow
{
    private const string LastGameMode = "last_game_mode";
    private const float Alpha = 0.6f;
    private const float FadeDuration = 1f;

    public static void Init(EnvironmentUI environment)
    {
        environment._gameMode = (EGameMode)PlayerPrefs.GetInt(LastGameMode, 0);
        var current = environment.GetGameModeGlow(environment._gameMode);
        foreach (var glow in GetGlows(environment))
        {
            var active = glow == current;
            glow.color = new Color(1f, 1f, 1f, active ? Alpha : 0f);
            glow.gameObject.SetActive(active);
        }
    }

    public static void SetGameMode(EnvironmentUI environment, EGameMode gameMode)
    {
        if (environment._currentEnvironment != null)
        {
            environment._currentEnvironment.SetGameModeLogo(gameMode);
        }

        if (environment._gameMode == gameMode)
        {
            return;
        }

        environment._gameMode = gameMode;
        PlayerPrefs.SetInt(LastGameMode, (int)gameMode);
        PlayerPrefs.Save();
        FadeTo(environment, environment.GetGameModeGlow(gameMode));
    }

    private static void FadeTo(EnvironmentUI environment, Image target)
    {
        environment._currentSequence.Kill();
        var sequence = DOTween.Sequence();
        environment._currentSequence = sequence;
        var glows = GetGlows(environment);
        foreach (var glow in glows)
        {
            if (glow == target || glow.gameObject.activeSelf)
            {
                glow.gameObject.SetActive(true);
                sequence.Join(glow.DOFade(glow == target ? Alpha : 0f, FadeDuration));
            }
        }

        sequence.OnComplete(
            (Action)(
                () =>
                {
                    foreach (var glow in glows)
                    {
                        glow.gameObject.SetActive(glow == target);
                    }
                }
            )
        );
    }

    private static Image[] GetGlows(EnvironmentUI environment)
    {
        return [environment._topGlowRegularImage, environment._topGlowPveImage, environment._topGlowPvpSeasonImage];
    }
}
