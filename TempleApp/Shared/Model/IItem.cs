namespace TempleApp.Shared.Model;

public interface IItem
{
    Position Position { get; }
    
    char Symbol { get; }
    
    Color? Color { get; }
    
    string Name { get; }
    
    bool IsCollectable { get; }
    
    void Interact(Player player, Room room);
}