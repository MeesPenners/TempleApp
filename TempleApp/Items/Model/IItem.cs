using TempleApp.Shared.Model;

namespace TempleApp.Items.Model;

public interface IItem
{
    Position Position { get; init; }
}