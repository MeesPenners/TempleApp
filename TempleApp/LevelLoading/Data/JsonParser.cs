using System.Text.Json;
using TempleApp.Doors.Data;
using TempleApp.Shared.Model;

namespace TempleApp.LevelLoading.Data;

public sealed class JsonParser : IParserStrategy
{
    public TempleDto Parse(string input)
    {
        using var document = JsonDocument.Parse(input);
        var root = document.RootElement;

        var rooms = ParseRooms(root);
        var connections = ParseConnections(root);
        var player = ParsePlayer(root);

        return new TempleDto(rooms, connections, player);
    }

    private static List<RoomDto> ParseRooms(JsonElement root)
    {
        var rooms = new List<RoomDto>();

        if (!root.TryGetProperty("rooms", out var roomsElement) || roomsElement.ValueKind != JsonValueKind.Array)
        {
            return rooms;
        }

        foreach (var roomElement in roomsElement.EnumerateArray())
        {
            var items = ParseItems(roomElement);

            rooms.Add(new RoomDto(
                roomElement.GetProperty("id").GetInt32(),
                roomElement.GetProperty("type").GetString(),
                roomElement.GetProperty("width").GetInt32(),
                roomElement.GetProperty("height").GetInt32(),
                items));
        }

        return rooms;
    }

    private static List<ItemDto> ParseItems(JsonElement roomElement)
    {
        var items = new List<ItemDto>();

        if (!roomElement.TryGetProperty("items", out var itemsElement) || itemsElement.ValueKind != JsonValueKind.Array)
        {
            return items;
        }

        foreach (var itemElement in itemsElement.EnumerateArray())
        {
            var type = itemElement.TryGetProperty("type", out var typeElement) ? typeElement.GetString() ?? string.Empty : string.Empty;
            var x = itemElement.TryGetProperty("x", out var xElement) ? xElement.GetInt32() : 0;
            var y = itemElement.TryGetProperty("y", out var yElement) ? yElement.GetInt32() : 0;
            var damage = itemElement.TryGetProperty("damage", out var damageElement) ? damageElement.GetInt32() : 0;
            var color = itemElement.TryGetProperty("color", out var colorElement) ? colorElement.GetString() : null;

            items.Add(new ItemDto(type, x, y, damage, color));
        }

        return items;
    }

    private static List<ConnectionDto> ParseConnections(JsonElement root)
    {
        var connections = new List<ConnectionDto>();

        if (!root.TryGetProperty("connections", out var connectionsElement) || connectionsElement.ValueKind != JsonValueKind.Array)
        {
            return connections;
        }

        foreach (var connectionElement in connectionsElement.EnumerateArray())
        {
            connections.Add(ParseConnection(connectionElement));
        }

        return connections;
    }

    private static ConnectionDto ParseConnection(JsonElement connection)
    {
        List<DoorDto> doorDtos = new();

        if (connection.TryGetProperty("doors", out JsonElement doorsElement) &&
            doorsElement.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement doorElement in doorsElement.EnumerateArray())
            {
                string type = doorElement.TryGetProperty("type", out JsonElement typeElement)
                    ? typeElement.GetString() ?? string.Empty
                    : string.Empty;

                string? color = doorElement.TryGetProperty("color", out JsonElement colorElement)
                    ? colorElement.GetString()
                    : null;

                int noOfStones = doorElement.TryGetProperty("no_of_stones", out JsonElement stonesElement)
                    ? stonesElement.GetInt32()
                    : 0;

                doorDtos.Add(new DoorDto(type, color, noOfStones));
            }
        }

        return new ConnectionDto(
            connection.TryGetProperty("NORTH", out var north) ? north.GetInt32() : 0,
            connection.TryGetProperty("EAST", out var east) ? east.GetInt32() : 0,
            connection.TryGetProperty("SOUTH", out var south) ? south.GetInt32() : 0,
            connection.TryGetProperty("WEST", out var west) ? west.GetInt32() : 0,
            doorDtos);
    }

    private static PlayerDto? ParsePlayer(JsonElement root)
    {
        if (!root.TryGetProperty("player", out var player))
        {
            return null;
        }

        return new PlayerDto(
            player.GetProperty("startRoomId").GetInt32(),
            player.GetProperty("startX").GetInt32(),
            player.GetProperty("startY").GetInt32(),
            player.GetProperty("lives").GetInt32());
    }
}
