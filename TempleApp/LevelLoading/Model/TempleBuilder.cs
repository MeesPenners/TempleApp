using TempleApp.Shared.Model;
namespace TempleApp.LevelLoading.Model;

public sealed class TempleBuilder : ITempleBuilder
{
    public void AddRoom(int id, int height, int width)
    {
    }

    public void AddItem(int roomId, Item item)
    {
    }

    public void AddConnection(int north, int east, int south, int west, IDoor door)
    {
    }

    public Level Build() => new();
}

