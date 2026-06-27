using TempleApp.Shared.Model;
namespace TempleApp.LevelLoading.Model;

public interface ITempleBuilder
{
    void AddRoom(int id, int height, int width);
    void AddItem(int roomId, Item item);
    void AddConnection(int north, int east, int south, int west, IDoor door);
    Level Build();
}

