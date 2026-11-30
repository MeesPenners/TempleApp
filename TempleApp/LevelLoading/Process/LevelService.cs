using TempleApp.LevelLoading.Data;
using TempleApp.LevelLoading.Model;
using TempleApp.Shared.Model;

namespace TempleApp.LevelLoading.Process;

public sealed class LevelService(IReader reader, IParserStrategy parser)
{
    private IReader Reader { get; } = reader;
    private IParserStrategy Parser { get; } = parser;

    public GameState LoadGameState(string path)
    {
        string input = Reader.Read(path);
        TempleDto data = Parser.Parse(input);

        if (data.Player == null)
        {
            throw new InvalidOperationException("Player data is missing in the level file.");
        }

        PrintDtos(data); // used for debugging

        TempleBuilder builder = new TempleBuilder();
        TempleDirector director = new TempleDirector();

        director.BuildTemple(data, builder);
        Temple temple = builder.Build(data.Player.StartRoomId);

        Player player = new Player(
            data.Player.Lives,
            data.Player.Position);

        return new GameState(
            temple,
            player,
            temple.StartRoom);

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
        string doors = connection.Doors.Count == 0
            ? "[]"
            : $"[{string.Join(", ", connection.Doors.Select(FormatDoor))}]";

        return $"ConnectionDto(North={connection.North}, East={connection.East}, South={connection.South}, West={connection.West}, Doors={doors})";
    }

    private static string FormatPlayer(PlayerDto? player)
    {
        if (player is null)
        {
            return "null";
        }

        return $"PlayerDto(StartRoomId={player.StartRoomId}, Position=X:{player.StartX}Y:{player.StartY}, Lives={player.Lives})";
    }

    private static string FormatDoor(TempleApp.Doors.Data.DoorDto door)
    {
        return $"DoorDto(Type={door.Type}, Color={door.Color ?? "null"}, NoOfStones={door.NoOfStones})";
    }
}
