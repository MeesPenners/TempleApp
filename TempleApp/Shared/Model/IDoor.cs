using TempleApp.Doors.Model;

namespace TempleApp.Shared.Model;

public interface IDoor
{
    DoorSymbolType SymbolType { get; }
    
    Color? RenderColor { get; }
    bool CanPass(Player player, Room room);

    void OnPlayerPassed(Player player, Room room);

    void Toggle();
}