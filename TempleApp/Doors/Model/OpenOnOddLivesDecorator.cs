using TempleApp.Shared.Model;

namespace TempleApp.Doors.Model;

public class OpenOnOddLivesDecorator : DoorDecorator
{
    public OpenOnOddLivesDecorator(IDoor wrapped) : base(wrapped)
    {
        
    }

    public override bool CanPass(Player player, Room room)
    {
        return base.CanPass(player, room)
               && player.Lives % 2 == 1;
    }
}