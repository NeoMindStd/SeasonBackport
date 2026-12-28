using EFT;
using Il2CppInterop.Runtime;
using Il2CppGeneric = Il2CppSystem.Collections.Generic;

namespace SPTushonka.SeasonBackport.Bots;

internal static class WedgeTactics
{
    extension(BossWedge tactics)
    {
        public bool IsLocal
        {
            get { return tactics._bossLogic == null; }
        }
    }

    extension(BaseWedgeLayer layer)
    {
        // The layers read this object of their boss in every decision
        public void EnsureTactics()
        {
            if (layer._boss.BossLogic == null)
            {
                layer._boss.BossLogic = CreateLocal(layer._owner);
            }
        }
    }

    // The constructor would look for the zones of a boss and join his group
    private static BossWedge CreateLocal(BotOwner bot)
    {
        return new BossWedge(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossWedge>.NativeClassPtr))
        {
            _owner = bot,
            _allWedgeZones = new Il2CppGeneric.List<AIPlaceInfo>(),
            _flankNavMetrics = new BossWedgeFlankNavMetrics(),
        };
    }
}
