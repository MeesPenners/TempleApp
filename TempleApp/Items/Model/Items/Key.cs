using TempleApp.Shared.Model;

namespace TempleApp.Items.Model.Items;

public class Key : IItem
{
    public required Position Position { get; init; }
    public required Color Color { get; init; }
    
    Color? IItem.Color => Color;

    public char Symbol => 'K';
    
    public string Name => $"{Color} Key";
    
    public bool IsCollectable => true;

    public void Interact(Player player, Room room)
    {
        player.AddKey(Color);
        room.RemoveItem(this);
    }
}