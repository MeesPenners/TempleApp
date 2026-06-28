using TempleApp.Shared.Model;

namespace TempleApp.Items.Model.Items;

public class PressurePlate : IItem
{
    public required Position Position { get; init; }
    public Color? Color => null;
    
    public char Symbol => 'T';

    public bool IsActivated { get; private set; }
    
    public string Name => "Pressure Plate";
    
    public bool IsCollectable => false;

    public void Interact(Player player, Room room)
    {
        if (IsActivated)
        {
            return;
        }

        IsActivated = true;
        room.ToggleDoors();
    }
}