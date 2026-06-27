using TempleApp.Shared.Model;

namespace TempleApp.Items.Model.Items;

public class BoobyTrap : IItem
{
    public required Position Position { get; init; }
    public required int Damage { get; init; }
    public bool DisappearsAfterUse { get; init; }

    public bool IsActive { get; private set; } = true;

    public int Trigger()
    {
        if (!IsActive)
        {
            return 0;
        }

        if (DisappearsAfterUse)
        {
            IsActive = false;
        }

        return Damage;
    }
}