using TempleApp.Shared.Process;
namespace TempleApp.Rendering.Process;

public class RenderService
{
    private  readonly List<IGameObserver> _observers = new();
    
    public void Subscribe(IGameObserver observer)
    {
        _observers.Add(observer);
    }
    
    public void Unsubscribe(IGameObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyAll(GameUpdate update)
    {
        if (!update.ShouldRender)
        {
            return;
        }
        
        foreach (IGameObserver observer in _observers)
        {
            observer.OnStateChanged(update);
        }
    }
}