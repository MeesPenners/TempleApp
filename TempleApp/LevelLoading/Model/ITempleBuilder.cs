using TempleApp.Shared.Model;
using TempleApp.Shared.Process;
namespace TempleApp.LevelLoading.Model;

public interface ITempleBuilder
{
    void AddRoom(int id, int width, int height);
    void AddItem(int roomId, IItem item);
    void AddConnection(
        int fromRoomId, 
        Direction direction, 
        int targetRoomId, 
        IDoor? door = null);
    Temple Build(int startRoomId);
}

