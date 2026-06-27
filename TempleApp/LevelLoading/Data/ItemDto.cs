namespace TempleApp.LevelLoading.Data;

public sealed class ItemDto(string type = "", int x = 0, int y = 0, int damage = 0, string? color = null)
{
    public string Type { get; } = type;
    public int X { get; } = x;
    public int Y { get; } = y;
    public int Damage { get; } = damage;
    public string? Color { get; } = color;
}
