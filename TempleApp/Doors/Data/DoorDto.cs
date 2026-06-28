using TempleApp.Shared.Model;

namespace TempleApp.Doors.Data;

public sealed class DoorDto(string type = "", string? color = null, int noOfStones = 0)
{
    public string Type { get; } = type;
    public string? Color { get; } = color;
    public int NoOfStones { get; } = noOfStones;
}
