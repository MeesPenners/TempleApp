using TempleApp.Rendering.Process;
using TempleApp.Shared.Process;

namespace TempleApp.Rendering.Presentation;

/// <summary>
/// Forwards each local render update to the remote connection interface.
/// This keeps spectator refreshes on the same render rhythm as the local player view.
/// </summary>
public class RemoteSpectatorObserver : IGameObserver
{
    private readonly IRemoteConnection _connection;

    public RemoteSpectatorObserver(IRemoteConnection connection)
    {
        _connection = connection;
    }

    public void OnStateChanged(GameUpdate update)
    {
        if (!update.ShouldRender)
        {
            return;
        }

        _connection.SendUpdate(update);
    }
}

