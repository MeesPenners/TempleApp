using TempleApp.Shared.Model;
using TempleApp.Shared.Process;
using TempleApp.Doors.Presentation;
namespace TempleApp.Rendering.Presentation;

public class ConsoleRenderer
{

    public readonly DoorRenderer _doorRenderer = new();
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
                Connection? connection = room.GetConnectionAtPosition(position);

                if (player.Position.X == x && player.Position.Y == y)
                {
                    DrawCell('X', x, room.Width);
                }
                else if (item != null)
                {
                    DrawItem(item, x, room.Width);
                }
                else if (connection != null)
                {
                    DrawConnection(connection, player, room, x, room.Width);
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
    
    private void DrawConnection(
        Connection connection,
        Player player,
        Room room,
        int x,
        int roomWidth)
    {
        char symbol = _doorRenderer.GetSymbol(connection, player, room);

        ConsoleColor originalColor = Console.ForegroundColor;

        Color? doorColor = _doorRenderer.GetColor(connection);

        if (doorColor.HasValue)
        {
            Console.ForegroundColor = ToConsoleColor(doorColor.Value);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
        }

        DrawCell(symbol, x, roomWidth);

        Console.ForegroundColor = originalColor;
    }
}