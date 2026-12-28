using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Routers;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.PostLoad)]
public sealed class ImagesLoader(ImageRouter imageRouter, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var folder = Path.Combine(database.DataFolder, "images");
        foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
        {
            var route = Path.ChangeExtension(Path.GetRelativePath(folder, file), null).Replace('\\', '/');
            imageRouter.AddRoute($"/files/{route}", file);
        }

        return Task.CompletedTask;
    }
}
