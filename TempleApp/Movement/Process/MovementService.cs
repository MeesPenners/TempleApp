using TempleApp.Shared.Process;
using TempleApp.Shared.Model;

namespace TempleApp.Movement.Process;

public class MovementService
{
    public MoveResult TryMove(GameState gameState, Direction direction)
    {
        Room currentRoom = gameState.CurrentRoom;
        Player player = gameState.Player;
        
        Position nextPosition = GetNextPosition(player.Position, direction);
        
        Connection? connection = currentRoom.GetConnectionAt(direction);

        if (connection != null && connection.Position.Equals(nextPosition))
        {
            return TryMoveThroughConnection(gameState, connection, direction);
        }

        if (currentRoom.IsWall(nextPosition))
        {
            return new MoveResult(
                MoveResultType.BlockedByWall,
                "You cannot move through a wall.",
                true);
        }
        
        player.MoveTo(nextPosition);
        
        IItem? item = currentRoom.GetItemAt(player.Position);

        if (item != null)
        {
            item.Interact(player, currentRoom);
            
            string message = item.IsCollectable
                ? $"You picked up {item.Name}."
                : $"You interacted with {item.Name}.";
            
            return new MoveResult(
                MoveResultType.ItemInteraction,
                message,
                true);
        }
        
        return new MoveResult(
            MoveResultType.Moved,
            "You moved.",
            true);
    }

    private MoveResult TryMoveThroughConnection(
        GameState gameState,
        Connection connection,
        Direction direction)
    {
        Room currentRoom = gameState.CurrentRoom;
        Player player = gameState.Player;

        if (!connection.CanPass(player, currentRoom))
        {
            return new MoveResult(
                MoveResultType.BlockedByDoor,
                "The door is locked",
                true);
        }
        
        Room targetRoom = gameState.CurrentLevel.GetRoom(connection.TargetRoomId);
        
        gameState.ChangeRoom(targetRoom);

        Position spawnPosition = GetSpawnPosition(direction, targetRoom);
        
        player.MoveTo(spawnPosition);
        
        connection.OnPlayerPassed(player, currentRoom);

        MoveResult? itemResult = HandleItemInteraction(targetRoom, player);

        if (itemResult != null)
        {
            return itemResult;
        }
        
        return new MoveResult(
            MoveResultType.ChangedRoom,
            "You entered another room.",
            true
            );
    }
    
    private MoveResult? HandleItemInteraction(Room room, Player player)
    {
        IItem? item = room.GetItemAt(player.Position);

        if (item == null)
        {
            return null;
        }

        item.Interact(player, room);

        string message = item.IsCollectable
            ? $"You picked up {item.Name}."
            : $"You interacted with {item.Name}.";

        return new MoveResult(
            MoveResultType.ItemInteraction,
            message,
            true);
    }

    private Position GetNextPosition(Position position, Direction direction)
    {
        return direction switch
        {
            Direction.North => new Position(position.X, position.Y - 1),
            Direction.South => new Position(position.X, position.Y + 1),
            Direction.East => new Position(position.X + 1, position.Y),
            Direction.West => new Position(position.X - 1, position.Y),
            _ => throw new ArgumentOutOfRangeException(nameof(direction))
        };
    }

    private Position GetSpawnPosition(Direction direction, Room targetRoom)
    {
        int middleX = targetRoom.Width / 2;
        int middleY = targetRoom.Height / 2;

        return direction switch
        {
            Direction.North => new Position(middleX, targetRoom.Height - 2),
            Direction.South => new Position(middleX, 1),
            Direction.East => new Position(1, middleY),
            Direction.West => new Position(targetRoom.Width - 2, middleY),
            _ => throw new ArgumentOutOfRangeException(nameof(direction))
        };
    }
}