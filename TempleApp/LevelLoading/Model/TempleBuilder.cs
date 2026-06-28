using TempleApp.Shared.Model;
using TempleApp.Shared.Process;
namespace TempleApp.LevelLoading.Model;

public sealed class TempleBuilder : ITempleBuilder
{
    private readonly Dictionary<int, Room> _rooms = new();
    
    public void AddRoom(int id, int width, int height)
    {
        _rooms[id] = new Room(id, width, height);
    }

    public void AddItem(int roomId, IItem item)
    {
        _rooms[roomId].AddItem(item);
    }

    public void AddConnection(
        int fromRoomId, 
        Direction direction, 
        int targetRoomId, 
        IDoor? door = null)
    {
        Room room = _rooms[fromRoomId];
        Position position = GetConnectionPosition(room, direction);

        Connection connection = new Connection(
            direction,
            targetRoomId,
            position,
            door);
        
        room.AddConnection(connection);
    }

    public Temple Build(int startRoomId)
    {
        Room startRoom = _rooms[startRoomId];
        return new Temple(_rooms.Values, startRoom);
    }

    private static Position GetConnectionPosition(Room room, Direction direction)
    {
        int middleX = room.Width / 2;
        int middleY = room.Height / 2;

        return direction switch
        {
            Direction.North => new Position(middleX, 0),
            Direction.East => new Position(room.Width - 1, middleY),
            Direction.South => new Position(middleX, room.Height - 1),
            Direction.West => new Position(0, middleY),
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };
    }
}

