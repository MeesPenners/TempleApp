using TempleApp.Doors.Model;
using TempleApp.Shared.Model;
using TempleApp.Shared.Process;

namespace TempleApp.Doors.Presentation;

public class DoorRenderer
{
    public char GetSymbol(Connection connection, Player player, Room room)
    {
        if (connection.Door == null)
        {
            return ' ';
        }

        IDoor door = connection.Door;
        bool isOpen = door.CanPass(player, room);

        if (door.SymbolType == DoorSymbolType.Toggle)
        {
            return isOpen ? ' ' : '⊥';
        }

        if (door.SymbolType == DoorSymbolType.ClosingGate)
        {
            return isOpen ? 'O' : GetNormalDoorSymbol(connection.Direction);
        }

        return isOpen ? ' ' : GetNormalDoorSymbol(connection.Direction);
    }

    public Color? GetColor(Connection connection)
    {
        return connection.Door?.RenderColor;
    }

    private char GetNormalDoorSymbol(Direction direction)
    {
        return direction switch
        {
            Direction.North => '=',
            Direction.South => '=',
            Direction.East => '|',
            Direction.West => '|',
            _ => '?'
        };
    }
}