using TempleApp.Shared.Model;

namespace TempleApp.Shared.Process;

public class GameUpdate
{
    public Room Room { get; }
    
    public Player Player { get; }
    
    public string Message { get; }
    
    public bool ShouldRender { get; }

    public GameUpdate(Room room, Player player, string message, bool shouldRender)
    {
        Room = room;
        Player = player;
        Message = message;
        ShouldRender = shouldRender;
    }
}