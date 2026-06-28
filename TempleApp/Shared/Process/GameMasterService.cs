using TempleApp.Rendering.Process;
using TempleApp.Shared.Model;

namespace TempleApp.Shared.Process;
public class GameMasterService : IGameMaster
{
    private readonly GameState _state;
    private readonly RenderService _renderService;
    private readonly object _syncRoot = new();

    public GameMasterService(GameState state, RenderService renderService)
    {
        _state = state;
        _renderService = renderService;
    }

    public void AddItem(int roomId, IItem item)
    {
        lock (_syncRoot)
        {
            Room room = _state.CurrentLevel.GetRoom(roomId);
            room.AddItem(item);

            // Push an immediate update so local player and spectator stay in sync.
            _renderService.NotifyAll(new GameUpdate(
                _state.CurrentRoom,
                _state.Player,
                $"Game master added {item.Name} to room {roomId}.",
                true));
        }
    }
}

