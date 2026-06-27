using TempleApp.Shared.Model;

namespace TempleApp.Items.Model.Items;

public class Key : IItem
{
    public required Position Position { get; init; }
    public required Color Color { get; init; }

    public bool IsPickedUp { get; private set; }

    public void PickUp()
    {
        IsPickedUp = true;
    }
}