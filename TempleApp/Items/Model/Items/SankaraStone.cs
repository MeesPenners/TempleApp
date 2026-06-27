using TempleApp.Shared.Model;

namespace TempleApp.Items.Model.Items;

public class SankaraStone : IItem
{
    public required Position Position { get; init; }

    public bool IsCollected { get; private set; }

    public void Collect()
    {
        IsCollected = true;
    }
}