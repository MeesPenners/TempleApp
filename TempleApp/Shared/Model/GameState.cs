namespace TempleApp.Shared.Model;

public class GameState
{
    public Temple CurrentLevel { get; private set; }
    public Player Player { get; private set; }
    public Room CurrentRoom { get; private set; }
    
    public GameState(Temple currentLevel, Player player, Room currentRoom)
    {
        CurrentLevel = currentLevel;
        Player = player;
        CurrentRoom = currentRoom;
    }
    
    public void ChangeRoom(Room room)
    {
        CurrentRoom = room;
    }
    
    public bool IsWon()
    {
        return Player.StoneCount() >= 5;
    }
    
    public bool IsLost()
    {
        return Player.Lives <= 0;
    }
}