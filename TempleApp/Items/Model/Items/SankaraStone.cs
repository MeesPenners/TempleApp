using TempleApp.Shared.Model;

namespace TempleApp.Items.Model.Items;

public class SankaraStone : IItem
{
    public required Position Position { get; init; }
    
   public Color? Color => TempleApp.Shared.Model.Color.Magenta;
    
    public char Symbol => 'S';
    
    public string Name => "Sankara Stone";

    public bool IsCollectable => true;

    public void Interact(Player player, Room room)
    {
        player.CollectStone();
        room.RemoveItem(this);
    }
}