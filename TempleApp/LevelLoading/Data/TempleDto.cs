namespace TempleApp.LevelLoading.Data;

public sealed class TempleDto(List<RoomDto> rooms, List<ConnectionDto> connections, PlayerDto? player = null)
{
    public List<RoomDto> Rooms { get; } = rooms;
    public List<ConnectionDto> Connections { get; } = connections;
    public PlayerDto? Player { get; } = player;
}
