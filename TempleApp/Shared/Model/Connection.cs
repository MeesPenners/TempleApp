using TempleApp.Shared.Process;

namespace TempleApp.Shared.Model;

public class Connection
{
    public Direction Direction { get; }
    public int TargetRoomId { get; }
    public Position Position { get; }
    public IDoor? Door { get; }

    public Connection(
        Direction direction,
        int targetRoomId,
        Position position,
        IDoor? door = null)
    {
        Direction = direction;
        TargetRoomId = targetRoomId;
        Position = position;
        Door = door;
    }

    public bool CanPass(Player player, Room room)
    {
        if (Door == null)
        {
            return true;
        }

        return Door.CanPass(player, room);
    }

    public void OnPlayerPassed(Player player, Room room)
    {
        Door?.OnPlayerPassed(player, room);
    }
}