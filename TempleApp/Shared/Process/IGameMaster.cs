using TempleApp.Shared.Model;

namespace TempleApp.Shared.Process;
public interface IGameMaster
{
    void AddItem(int roomId, IItem item);
}

