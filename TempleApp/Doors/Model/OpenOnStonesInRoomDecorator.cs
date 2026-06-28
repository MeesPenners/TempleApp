using TempleApp.Shared.Model;

namespace TempleApp.Doors.Model;

public class OpenOnStonesInRoomDecorator : DoorDecorator
{
    private readonly int _requiredStoneCount;

    public OpenOnStonesInRoomDecorator(IDoor wrapped, int requiredStoneCount) : base(wrapped)
    {
        _requiredStoneCount = requiredStoneCount;
    }

    public override bool CanPass(Player player, Room room)
    {
        return base.CanPass(player, room)
               && room.StonesRemaining() == _requiredStoneCount;
    }
}