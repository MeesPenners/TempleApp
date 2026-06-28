using TempleApp.Doors.Data;

namespace TempleApp.LevelLoading.Data;

public sealed class ConnectionDto(int north = 0, int east = 0, int south = 0, int west = 0, List<DoorDto>? doors = null)
{
    public int North { get; } = north;
    public int East { get; } = east;
    public int South { get; } = south;
    public int West { get; } = west;
    public List<DoorDto> Doors { get; } = doors ?? [];
}
