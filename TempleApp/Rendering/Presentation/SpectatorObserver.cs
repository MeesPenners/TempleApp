using TempleApp.Shared.Process;
using TempleApp.Rendering.Process;
namespace TempleApp.Rendering.Presentation;

public class SpectatorObserver : IGameObserver
{
   public GameUpdate? LastUpdate { get; private set; }
    
    public void OnStateChanged(GameUpdate update)
    {
        if (!update.ShouldRender)
        {
            return;
        }

        LastUpdate = update;
    }
}