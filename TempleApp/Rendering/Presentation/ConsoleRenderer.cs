using TempleApp.Shared.Process;
namespace TempleApp.Rendering.Presentation;

public class ConsoleRenderer
{
    public void Render(GameUpdate update)
    {
        Console.Clear();
        
        DrawRoom(update.Room, update.Player);

        Console.WriteLine();
        Console.WriteLine($"Lives: {update.Player.Lives}");
        Console.WriteLine($"Stones: {update.Player.StoneCount()}");
        Console.WriteLine(update.Message);
    }
}