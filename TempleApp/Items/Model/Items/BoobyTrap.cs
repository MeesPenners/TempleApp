using TempleApp.Shared.Model;

namespace TempleApp.Items.Model.Items;

public class BoobyTrap : IItem
{
    public required Position Position { get; init; }
    public required int Damage { get; init; }
    public bool DisappearsAfterUse { get; init; }
    
    public Color? Color => null;
    
    public string Name => "Booby Trap";
    
    public bool IsCollectable => false;
    
    public char Symbol => DisappearsAfterUse ? '@' : 'O';

    public bool _isActive = true;

    public void Interact(Player player, Room room)
    {
        if (!_isActive)
        {
            return;
        }
        
        player.TakeDamage(Damage);
        
        if (DisappearsAfterUse)
        {
            _isActive = false;
            room.RemoveItem(this);
        }
    }
}