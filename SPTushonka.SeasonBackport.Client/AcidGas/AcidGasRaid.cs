using System;
using Audio.Effects;
using EFT;
using EFT.GameTriggers;
using EFT.HealthSystem;
using EFT.UI;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.AcidGas.Screen;
using Systems.Effects;
using UnityEngine;

namespace SPTushonka.SeasonBackport.AcidGas;

public class AcidGasRaid(IntPtr pointer) : MonoBehaviour(pointer)
{
    private const string EnterTrigger = "acid_intoxication_enter_";
    private const string ExitTrigger = "acid_intoxication_exit_";

    private Player _player;
    private EffectDescription _effect;
    private AcidIntoxicationScreenEffect _screen;
    private AcidIntoxicationHearingEffect _hearing;
    private int _zones;
    private bool _isActive;

    internal static AcidGasRaid Current { get; private set; }

    [HideFromIl2Cpp]
    internal AcidImageEffects Images
    {
        get { return _screen.Images; }
    }

    internal static void Start(GameWorld world)
    {
        var settings = AcidGasSettings.Read();
        if (settings == null)
        {
            return;
        }

        foreach (var handler in FindObjectsOfType<HandlerEffect>())
        {
            var trigger = handler._triggerId;
            var isEnter = trigger.StartsWith(EnterTrigger, StringComparison.Ordinal);
            if (isEnter || trigger.StartsWith(ExitTrigger, StringComparison.Ordinal))
            {
                if (Current == null)
                {
                    Current = Create(world, settings);
                }

                Current.Watch(trigger, isEnter ? Current.Enter : Current.Leave);
            }
        }
    }

    internal static EffectDescription GetEffect(IHealthController health)
    {
        if (Current == null || !Current._isActive || health?.Pointer != Current._player.HealthController.Pointer)
        {
            return null;
        }

        return Current._effect;
    }

    private static AcidGasRaid Create(GameWorld world, AcidIntoxicationScreenSettings settings)
    {
        if (!ClassInjector.IsTypeRegisteredInIl2Cpp<AcidGasRaid>())
        {
            ClassInjector.RegisterTypeInIl2Cpp<AcidGasRaid>();
        }

        var raid = world.gameObject.AddComponent<AcidGasRaid>();
        raid._player = world.MainPlayer;
        raid._effect = AcidIntoxication.Describe();
        raid._screen = new AcidIntoxicationScreenEffect(settings, raid.transform);
        raid._hearing = new AcidIntoxicationHearingEffect();
        return raid;
    }

    private static void RefreshIcons()
    {
        foreach (var panel in FindObjectsOfType<CharacterHealthPanel>(true))
        {
            panel._updateRequired |= panel._healthController != null;
        }

        foreach (var panel in FindObjectsOfType<EffectsPanel>(true))
        {
            panel._updateRequired |= panel._healthController != null;
        }
    }

    private void Watch(string trigger, Action action)
    {
        TriggersEmitter.Instance.Subscribe(
            trigger,
            (Action<TriggerEvent>)(
                entry =>
                {
                    if (entry.OriginPlayerRaidId == _player.RaidId)
                    {
                        action();
                    }
                }
            )
        );
    }

    private void Enter()
    {
        _zones++;
        var health = _player.HealthController;
        if (!_isActive && health.IsAlive && health.DamageCoeff > 0f)
        {
            _isActive = true;
            _screen.Show();
            _hearing.Enable();
            RefreshIcons();
        }
    }

    private void Leave()
    {
        _zones = Math.Max(0, _zones - 1);
        if (_isActive && _zones == 0)
        {
            _isActive = false;
            _screen.Hide();
            _hearing.Disable();
            RefreshIcons();
        }
    }

    private void Update()
    {
        if (!_player.HealthController.IsAlive)
        {
            _screen.Hide();
        }

        _screen.Tick(Time.deltaTime);
        _hearing.Tick(Time.deltaTime);
    }

    private void OnDestroy()
    {
        Current = null;
        _screen.Stop();
        _hearing.Stop();
    }
}
