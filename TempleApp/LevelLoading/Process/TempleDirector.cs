using TempleApp.LevelLoading.Data;
using TempleApp.LevelLoading.Model;
using TempleApp.Shared.Model;

namespace TempleApp.LevelLoading.Process;

public sealed class TempleDirector
{
    public void BuildTemple(TempleDto data, ITempleBuilder builder)
    {
        foreach (var room in data.Rooms)
        {
            builder.AddRoom(room.Id, room.Height, room.Width);

            foreach (var item in room.Items)
            {
                builder.AddItem(room.Id, new Item());
            }
        }

        foreach (var connection in data.Connections)
        {
            builder.AddConnection(
                connection.North,
                connection.East,
                connection.South,
                connection.West,
                new DoorAdapter());
        }
    }

    private sealed class DoorAdapter : IDoor
    {
    }
}
