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
