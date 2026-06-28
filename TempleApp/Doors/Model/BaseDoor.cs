using TempleApp.Shared.Model;

namespace TempleApp.Doors.Model;

public class BaseDoor : IDoor
{
    public DoorSymbolType SymbolType => DoorSymbolType.Normal;
    public Color? RenderColor => null;
    
    public bool CanPass(Player player, Room room)
    {
        return true;
    }

    public void OnPlayerPassed(Player player, Room room)
    {
        //
    }

    public void Toggle()
    {
        //
    }
}