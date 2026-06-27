using TempleApp.Shared.Process;
namespace TempleApp.Rendering.Process;

public interface IGameObserver
{
    void OnStateChanged(GameUpdate update);
}