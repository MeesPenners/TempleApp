using TempleApp.Shared.Model;

namespace TempleApp.LevelLoading.Data;

public sealed class PlayerDto(int startRoomId = 0, int startX = 0, int startY = 0, int lives = 0)
{
    public int StartRoomId { get; } = startRoomId;
    public int StartX { get; } = startX;
    public int StartY { get; } = startY;
    public int Lives { get; } = lives;
}
