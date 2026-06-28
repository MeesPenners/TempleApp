using TempleApp.Shared.Model;

namespace TempleApp.Doors.Model;

public class ColoredDoorDecorator : DoorDecorator
{
    private readonly Color _requiredColor;

    public ColoredDoorDecorator(IDoor wrapped, Color requiredColor) : base(wrapped)
    {
        _requiredColor = requiredColor;
    }
    
    public override Color? RenderColor => _requiredColor;

    public override bool CanPass(Player player, Room room)
    {
        return base.CanPass(player, room)
               && player.HasKey(_requiredColor);
    }
}