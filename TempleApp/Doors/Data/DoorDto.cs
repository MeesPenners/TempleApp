using TempleApp.Shared.Model;

namespace TempleApp.Doors.Data;

public sealed class DoorDto(string type = "", Color color = default)
{
    public string Type { get; } = type;
    public Color Color { get; } = color;
}
