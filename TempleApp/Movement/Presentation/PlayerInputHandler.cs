using TempleApp.Shared.Process;
namespace TempleApp.Movement.Presentation;

public class PlayerInputHandler
{
    public PlayerInputHandler()
    {
        
    }
    
    public Direction ReadDirection()
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        
        return keyInfo.Key switch
        {
            ConsoleKey.UpArrow => Direction.North,
            ConsoleKey.LeftArrow => Direction.West,
            ConsoleKey.DownArrow => Direction.South,
            ConsoleKey.RightArrow => Direction.East,
            _ => ReadDirection()
        };
    }
}