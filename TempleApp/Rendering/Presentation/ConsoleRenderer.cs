using System.Linq.Expressions;
using TempleApp.Shared.Model;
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
    
    private void DrawRoom(Room room, Player player)
    {
        for (int y = 0; y < room.Height; y++)
        {
            for (int x = 0; x < room.Width; x++)
            {
                Position position = new Position(x, y);
                IItem? item = room.GetItemAt(position);

                char symbol;
                
                if (player.Position.X == x && player.Position.Y == y)
                {
                    symbol = 'X';
                }
                else if (item != null)
                {
                    symbol = item.Symbol;
                }
                else if (room.IsWall(position))
                {
                    symbol = '#';
                }
                else
                {
                    symbol = ' ';
                }
                
                DrawCell(symbol, x, room.Width);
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
}