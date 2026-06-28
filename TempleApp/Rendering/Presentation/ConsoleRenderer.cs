using TempleApp.Shared.Model;
using TempleApp.Shared.Process;
namespace TempleApp.Rendering.Presentation;

public class ConsoleRenderer
{
    public void Render(GameUpdate update)
    {
        Console.Clear();
        
        DrawRoom(update.Room, update.Player);

        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine($"Lives: {update.Player.Lives}");
        Console.WriteLine($"Stones: {update.Player.StoneCount()}");
        Console.WriteLine(update.Message);
    }
    
    private void DrawRoom(Room room, Player player)
    {
        for (int y = 0; y < room.Height; y++)
        {
            for (int x = 0; x < room.Width; x++)
            {
                Position position = new Position(x, y);
                IItem? item = room.GetItemAt(position);

                if (player.Position.X == x && player.Position.Y == y)
                {
                    DrawCell('X', x, room.Width);
                }
                else if (item != null)
                {
                    DrawItem(item, x, room.Width);
                }
                else if (room.IsWall(position))
                {
                    DrawWall(x, room.Width);
                }
                else
                {
                    DrawCell(' ', x, room.Width);
                }
            }

            Console.WriteLine();
        }
    }
    
    private void DrawCell(char symbol, int x, int roomWidth)
    {
        Console.Write(symbol);
        if (x < roomWidth - 1)
        {
            Console.Write(" ");
        }
    }
    
    private void DrawWall(int x, int roomWidth)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        
        Console.ForegroundColor = ConsoleColor.Yellow;
        DrawCell('#', x, roomWidth);
        Console.ForegroundColor = originalColor;
    }
    
    private void DrawItem(IItem item, int x, int roomWidth)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        
        if(item.Color.HasValue)
        {
            Console.ForegroundColor = ToConsoleColor(item.Color.Value);
        }
        
        DrawCell(item.Symbol, x, roomWidth);
        Console.ForegroundColor = originalColor;
    }
    
    private ConsoleColor ToConsoleColor(Color color)
    {
        return color switch
        {
            Color.Red => ConsoleColor.Red,
            Color.Green => ConsoleColor.Green,
            Color.Blue => ConsoleColor.Blue,
            Color.Yellow => ConsoleColor.Yellow,
            Color.Magenta => ConsoleColor.Magenta,
            _ => ConsoleColor.White
        };
    }
}