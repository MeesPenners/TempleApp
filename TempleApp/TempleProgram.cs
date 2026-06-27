using TempleApp.Items.Model;
using TempleApp.Items.Model.Items;
using TempleApp.Items.Presentation;
using TempleApp.Shared.Model;

namespace TempleApp;

public class TempleProgram
{
    public void Start()
    {
        var service = new TempleApp.LevelLoading.Process.LevelService(
            new TempleApp.LevelLoading.Data.FileReader(),
            new TempleApp.LevelLoading.Data.JsonParser());

        var path = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "TempleOfDoom.json"));

        _ = service.LoadLevel(path);
    }
}
