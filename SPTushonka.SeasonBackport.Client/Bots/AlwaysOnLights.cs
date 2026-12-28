using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bots;

internal static class AlwaysOnLights
{
    private static readonly HashSet<IntPtr> Lights = [];

    public static void Roll(BotOwner bot)
    {
        var chance = bot.LightAlwaysOnChance;
        if (chance > 0f && MyExtensions.IsTrue01(chance))
        {
            Lights.Add(bot.BotLight.Pointer);
        }
        else
        {
            Lights.Remove(bot.BotLight.Pointer);
        }
    }

    public static void Clear()
    {
        Lights.Clear();
    }

    extension(BotLight light)
    {
        public bool IsAlwaysOn
        {
            get { return Lights.Contains(light.Pointer); }
        }

        public float UpdateAlwaysOn(float distance)
        {
            if (light._owner.FlashGrenade.IsFlashed || !light._haveLight)
            {
                return distance;
            }

            light._curLightDist = distance;
            light.TurnOn(true);
            return light.IsEnable ? Mathf.Max(distance, light._owner.Settings.FileSettings.Look.VISIBLE_DISNACE_WITH_LIGHT) : distance;
        }
    }
}
