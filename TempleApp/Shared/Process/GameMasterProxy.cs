using TempleApp.Shared.Model;

namespace TempleApp.Shared.Process;
public class GameMasterProxy : IGameMaster
{
    private readonly GameMasterService _realGameMaster;
    private readonly IRemoteConnection _connection;

    public GameMasterProxy(GameMasterService realGameMaster, IRemoteConnection connection)
    {
        _realGameMaster = realGameMaster;
        _connection = connection;
    }

    public void AddItem(int roomId, IItem item)
    {
        _realGameMaster.AddItem(roomId, item);
        _connection.Send($"ADD_ITEM|room:{roomId}|item:{item.Name}|x:{item.Position.X}|y:{item.Position.Y}");
    }
}

