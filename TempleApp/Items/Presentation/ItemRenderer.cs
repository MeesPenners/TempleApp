using TempleApp.Shared.Model;
using TempleApp.Items.Model.Items;

namespace TempleApp.Items.Presentation;

public sealed class ItemRenderer
{
    public string GetSymbol(IItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return item switch
        {
            SankaraStone => "S",
            Key => "K",
            PressurePlate => "T",
            BoobyTrap trap => trap.DisappearsAfterUse ? "@" : "O",
            _ => "?"
        };
    }
}