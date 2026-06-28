namespace TempleApp.LevelLoading.Data;

public sealed class FileReader : IReader
{
    public string Read(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Level file was not found: {path}", path);
        }

        return File.ReadAllText(path);
    }
}

