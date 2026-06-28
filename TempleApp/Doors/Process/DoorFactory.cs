using TempleApp.Doors.Data;
using TempleApp.Doors.Model;
using TempleApp.Shared.Model;

namespace TempleApp.Doors.Process;

public class DoorFactory
{
    public IDoor? Create(IEnumerable<DoorDto> doorDtos)
    {
        List<DoorDto> doors = doorDtos.ToList();

        if (doors.Count == 0)
        {
            return null;
        }

        IDoor door = new BaseDoor();

        foreach (DoorDto dto in doors)
        {
            door = CreateDecorator(dto, door);
        }

        return door;
    }

    private IDoor CreateDecorator(DoorDto dto, IDoor wrapped)
    {
        string type = dto.Type.Trim().ToLowerInvariant();

        return type switch
        {
            "colored" => new ColoredDoorDecorator(
                wrapped,
                ParseColor(dto.Color)),

            "open on odd" => new OpenOnOddLivesDecorator(wrapped),

            "open on stones in room" => new OpenOnStonesInRoomDecorator(
                wrapped,
                dto.NoOfStones),

            "toggle" => new ToggleDoorDecorator(wrapped),

            "closing gate" => new ClosingGateDecorator(wrapped),

            _ => throw new InvalidOperationException($"Unknown door type: {dto.Type}")
        };
    }
    
    private Color ParseColor(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException("Door color is missing.");
        }

        if (Enum.TryParse(value.Trim(), true, out Color color))
        {
            return color;
        }

        throw new InvalidOperationException($"Unknown door color: {value}");
    }
}