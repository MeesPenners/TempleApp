using TempleApp.Items.Data;
using TempleApp.Shared.Model;
using TempleApp.Items.Model.Items;

namespace TempleApp.Items.Process;

public class ItemFactory
{
    public IItem Create(ItemDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return dto.Type switch
        {
            ItemType.Key => new Key
            {
                Position = dto.Position,
                Color = dto.Color
            },
            ItemType.PressurePlate => new PressurePlate
            {
                Position = dto.Position
            },
            ItemType.Boobytrap => new BoobyTrap
            {
                Position = dto.Position,
                Damage = dto.Damage,
                DisappearsAfterUse = dto.DisappearsAfterUse
            },
            ItemType.SankaraStone => new SankaraStone
            {
                Position = dto.Position
            },
            _ => throw new ArgumentOutOfRangeException(nameof(dto.Type), dto.Type, "Unsupported item type")
        };
    }

    public IReadOnlyList<IItem> CreateMany(IEnumerable<ItemDto> dtos)
    {
        ArgumentNullException.ThrowIfNull(dtos);
        return dtos.Select(Create).ToList();
    }
}