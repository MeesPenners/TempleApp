using TempleApp.Shared.Model;

namespace TempleApp.Doors.Model;

public abstract class DoorDecorator : IDoor
{
    protected readonly IDoor Wrapped;
    
    protected DoorDecorator(IDoor wrapped)
    {
        Wrapped = wrapped;
    }
    
    public virtual DoorSymbolType SymbolType => Wrapped.SymbolType;
    
    public virtual Color? RenderColor => Wrapped.RenderColor;
    
    public virtual bool CanPass(Player player, Room room)
    {
        return Wrapped.CanPass(player, room);
    }

    public virtual void OnPlayerPassed(Player player, Room room)
    {
        Wrapped.OnPlayerPassed(player, room);
    }
    
    public virtual void Toggle()
    {
        Wrapped.Toggle();
    }
}