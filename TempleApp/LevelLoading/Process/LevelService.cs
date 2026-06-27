using TempleApp.LevelLoading.Data;
using TempleApp.LevelLoading.Model;

namespace TempleApp.LevelLoading.Process;

public sealed class LevelService(IReader reader, IParserStrategy parser)
{
    private IReader Reader { get; } = reader;
    private IParserStrategy Parser { get; } = parser;

    public Level LoadLevel(string path)
    {
        var input = Reader.Read(path);
        var data = Parser.Parse(input);

        PrintDtos(data); // used for debugging

        var builder = new TempleBuilder();
        var director = new TempleDirector();

        director.BuildTemple(data, builder);
        return builder.Build();
    }
    // used for debugging
    private static void PrintDtos(TempleDto data)
    {
        Console.WriteLine("TempleDto:");
        Console.WriteLine("  Rooms:");

        foreach (var room in data.Rooms)
        {
            Console.WriteLine($"    {FormatRoom(room)}");
        }

        Console.WriteLine("  Connections:");

        foreach (var connection in data.Connections)
        {
            Console.WriteLine($"    {FormatConnection(connection)}");
        }

        Console.WriteLine($"  Player: {FormatPlayer(data.Player)}");
    }

    private static string FormatRoom(RoomDto room)
    {
        var items = room.Items.Count == 0
            ? "[]"
            : $"[{string.Join(", ", room.Items.Select(FormatItem))}]";

        return $"RoomDto(Id={room.Id}, Type={room.Type}, Width={room.Width}, Height={room.Height}, Items={items})";
    }

    private static string FormatItem(ItemDto item)
    {
        return $"ItemDto(Type={item.Type}, X={item.X}, Y={item.Y}, Damage={item.Damage}, Color={item.Color ?? "null"})";
    }

    private static string FormatConnection(ConnectionDto connection)
    {
        return $"ConnectionDto(North={connection.North}, East={connection.East}, South={connection.South}, West={connection.West}, Door={(connection.Door is null ? "null" : FormatDoor(connection.Door))})";
    }

    private static string FormatPlayer(PlayerDto? player)
    {
        if (player is null)
        {
            return "null";
        }

        return $"PlayerDto(StartRoomId={player.StartRoomId}, Position=X:{player.StartX}Y:{player.StartY}, Lives={player.Lives})";
    }

    private static string FormatDoor(Doors.Data.DoorDto door)
    {
        return $"DoorDto(Type={door.Type}, Color={door.Color})";
    }
}
