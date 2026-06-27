using TempleApp.Shared.Model;

namespace TempleApp.Items.Model.Items;

public class PressurePlate : IItem
{
    public required Position Position { get; init; }

    public bool IsActivated { get; private set; }

    public bool Trigger()
    {
        IsActivated = !IsActivated;
        return IsActivated;
    }
}