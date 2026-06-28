using TempleApp.Shared.Process;

namespace TempleApp.Shared.Model;

public class Room
{
    public int Id { get;  }
    public int Width { get; }
    public int Height { get; }

    private readonly List<IItem> _items = new();
    private readonly List<Connection> _connections = new();
    
    public Room(int id, int width, int height)
    {
        Id = id;
        Width = width;
        Height = height;
    }
    
    public void AddItem(IItem item)
    {
        _items.Add(item);
    }
    
    public void RemoveItem(IItem item)
    {
        _items.Remove(item);
    }

    public int StonesRemaining()
    {
        return _items.Count(item => item.Symbol == 'S');
    }

    public IItem? GetItemAt(Position position)
    {
        return _items.FirstOrDefault(item => item.Position.Equals(position));
    }
    
    public void AddConnection(Connection connection)
    {
        _connections.Add(connection);
    }

    public Connection? GetConnectionAt(Direction direction)
    {
        return _connections.FirstOrDefault(connection => connection.Direction == direction);
    }

    public void ToggleDoors()
    {
        foreach (Connection connection in _connections)
        {
            connection.Door?.Toggle();
        }
    }

    public Connection? GetConnectionAtPosition(Position position)
    {
        return _connections.FirstOrDefault(connection => connection.Position.Equals(position));
    }

    public bool IsWall(Position position)
    {
        bool isOutsideRoom =
            position.X == 0 ||
            position.Y == 0 ||
            position.X == Width - 1 ||
            position.Y == Height - 1;
        
        if (!isOutsideRoom)
        {
            return false;
        }

        return !_connections.Any(connection => connection.Position.Equals(position));
    }
}