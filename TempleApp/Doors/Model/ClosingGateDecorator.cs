using TempleApp.Shared.Model;

namespace TempleApp.Doors.Model;

public class ClosingGateDecorator : DoorDecorator
{
    private bool _hasClosedPermanently;

    public ClosingGateDecorator(IDoor wrapped)
        : base(wrapped)
    {
    }
    
    public override DoorSymbolType SymbolType => DoorSymbolType.ClosingGate;

    public override bool CanPass(Player player, Room room)
    {
        return base.CanPass(player, room)
               && !_hasClosedPermanently;
    }

    public override void OnPlayerPassed(Player player, Room room)
    {
        base.OnPlayerPassed(player, room);
        _hasClosedPermanently = true;
    }
}