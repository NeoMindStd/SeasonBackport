using System;
using Il2CppInterop.Runtime.Injection;

namespace SPTushonka.SeasonBackport.Povodyr.Brain;

internal static class InjectedLayers
{
    private static readonly Type[] Types =
    [
        typeof(PovadyrMidDist),
        typeof(PovadyrMidDistBoss),
        typeof(PovadyrRooms),
        typeof(PovadyrTargetLayer),
        typeof(PovadyrHiddenLayer),
        typeof(PovadyrFightRequest),
        typeof(PovadyrHoldPositionLayer),
        typeof(PovadyrRetreatLayer),
    ];

    // The item presets of the game stay empty when a bot class is injected while the plugins load
    public static void Register()
    {
        foreach (var type in Types)
        {
            if (!ClassInjector.IsTypeRegisteredInIl2Cpp(type))
            {
                ClassInjector.RegisterTypeInIl2Cpp(type);
            }
        }
    }
}
