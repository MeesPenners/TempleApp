using TempleApp.Shared.Model;

namespace TempleApp.Doors.Model;

public class ToggleDoorDecorator : DoorDecorator
{
    private bool _isOpen;
    
    public ToggleDoorDecorator(IDoor wrapped, bool isOpen = false) 
        : base(wrapped)
    {
        _isOpen = isOpen;
    }
    
    public override DoorSymbolType SymbolType => DoorSymbolType.Toggle;
    
    public override bool CanPass(Player player, Room room)
    {
        return base.CanPass(player, room)
                && _isOpen;
    }
    
    public override void Toggle()
    {
        _isOpen = !_isOpen;
    }
}