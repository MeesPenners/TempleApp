namespace TempleApp.LevelLoading.Data;

public sealed class FileReader : IReader
{
    public string Read(string path) => File.Exists(path) ? File.ReadAllText(path) : string.Empty;
}

