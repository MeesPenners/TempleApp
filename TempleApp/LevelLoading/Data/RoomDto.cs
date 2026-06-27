namespace TempleApp.LevelLoading.Data;

public sealed class RoomDto(int id = 0, string? type = null, int width = 0, int height = 0, List<ItemDto>? items = null)
{
    public int Id { get; } = id;
    public string? Type { get; } = type;
    public int Width { get; } = width;
    public int Height { get; } = height;
    public List<ItemDto> Items { get; } = items ?? [];
}
