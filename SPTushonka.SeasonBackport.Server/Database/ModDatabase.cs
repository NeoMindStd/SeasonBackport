using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Server;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(InjectionType.Singleton)]
public sealed class ModDatabase(ModHelper modHelper)
{
    public string DataFolder { get; } = Path.Combine(modHelper.GetAbsolutePathToModFolder(typeof(ModDatabase).Assembly), "SPT_Data");

    public string DatabaseFolder
    {
        get { return Path.Combine(DataFolder, "database"); }
    }

    public T Load<T>(string file)
    {
        return modHelper.GetJsonDataFromFile<T>(DatabaseFolder, file);
    }

    public string ReadConfig(string file)
    {
        return modHelper.GetRawFileData(Path.Combine(DataFolder, "configs"), file);
    }
}
