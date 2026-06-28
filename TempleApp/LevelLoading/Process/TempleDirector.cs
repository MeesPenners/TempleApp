using TempleApp.Doors.Process;
using TempleApp.Items.Model.Items;
using TempleApp.LevelLoading.Data;
using TempleApp.LevelLoading.Model;
using TempleApp.Shared.Model;
using TempleApp.Shared.Process;

namespace TempleApp.LevelLoading.Process;

public sealed class TempleDirector
{
    private readonly DoorFactory _doorFactory = new();
    
    public void BuildTemple(TempleDto data, ITempleBuilder builder)
    {
        foreach (RoomDto room in data.Rooms)
        {
            builder.AddRoom(room.Id,room.Width,room.Height);

            foreach (var itemDto in room.Items)
            {
                IItem item = CreateItem(itemDto);
                builder.AddItem(room.Id, item);
            }
        }

        foreach (ConnectionDto connection in data.Connections)
        {
            AddConnections(builder, connection);
        }
    }

    private void AddConnections(ITempleBuilder builder, ConnectionDto connection)
    {
        IDoor? door = _doorFactory.Create(connection.Doors);
        
        if (connection.North != 0 && connection.South != 0)
        {
            builder.AddConnection(connection.South, Direction.North, connection.North, door);
            builder.AddConnection(connection.North, Direction.South, connection.South, door);
        }
        
        if (connection.West != 0 && connection.East != 0)
        {
            builder.AddConnection(connection.East, Direction.West, connection.West, door);
            builder.AddConnection(connection.West, Direction.East, connection.East, door);
        }
    }

    private static IItem CreateItem(ItemDto itemDto)
    {
        Position position = new Position(itemDto.X, itemDto.Y);
        string type = itemDto.Type.ToLowerInvariant();

        if (type == "key")
        {
            return new Key
            {
                Position = position,
                Color = ParseColor(itemDto.Color)
            };
        }

        if (type == "sankara stone")
        {
            return new SankaraStone
            {
                Position = position
            };
        }

        if (type == "boobytrap")
        {
            return new BoobyTrap
            {
                Position = position,
                Damage = itemDto.Damage,
                DisappearsAfterUse = false
            };
        }

        if (type == "disappearing boobytrap")
        {
            return new BoobyTrap
            {
                Position = position,
                Damage = itemDto.Damage,
                DisappearsAfterUse = true
            };
        }

        if (type == "pressure plate")
        {
            return new PressurePlate
            {
                Position = position,
            };
        }
        
        throw new InvalidOperationException($"Unknown item type: {itemDto.Type}");
    }

    private static Color ParseColor(string? value)
    {
        if (Enum.TryParse(value, true, out Color color))
        {
            return color;
        }

        return default;
    }
}
