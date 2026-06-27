namespace TempleApp.Shared.Model;

public interface IItem
{
    Position Position { get; }
    
    void Interact(Player player, Room room);
}