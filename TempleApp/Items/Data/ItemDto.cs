using TempleApp.Shared.Model;

namespace TempleApp.Items.Data;

public sealed class ItemDto(ItemType type, Position position, int damage = 0, Color color = default)
{
    public ItemType Type { get; } = type;
    public Position Position { get; } = position;
    public int Damage { get; } = damage;
    public Color Color { get; } = color;
    
}
