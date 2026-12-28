using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace SPTushonka.SeasonBackport.Fika;

[BepInPlugin("com.sptushonka.seasonbackport.fika", "SPTushonka Season Backport Fika", SeasonBackport.Plugin.Version)]
[BepInDependency(SeasonBackport.Plugin.Id)]
[BepInDependency(FikaId, BepInDependency.DependencyFlags.SoftDependency)]
public class Plugin : BasePlugin
{
    private const string FikaId = "com.fika.core";

    public override void Load()
    {
        // A required dependency would log an error on every start without Fika
        if (IL2CPPChainloader.Instance.Plugins.ContainsKey(FikaId))
        {
            CoopSupport.Enable(this);
        }
    }
}
