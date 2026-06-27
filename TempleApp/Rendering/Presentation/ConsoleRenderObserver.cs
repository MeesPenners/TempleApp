using TempleApp.Rendering.Presentation;
using TempleApp.Shared.Process;

namespace TempleApp.Rendering.Presentation;

public class ConsoleRenderObserver
{
    private readonly ConsoleRenderer _consolerenderer;

    public ConsoleRenderObserver(ConsoleRenderer consolerenderer)
    {
        _consolerenderer = consolerenderer;
    }
    
    public void OnStateChanged(GameUpdate update)
    {
        if (!update.ShouldRender)
        {
            return;
        }

        _consolerenderer.Render(update);
    }
}