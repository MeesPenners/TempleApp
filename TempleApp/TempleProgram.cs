using TempleApp.Items.Model;
using TempleApp.Items.Model.Items;
using TempleApp.Items.Presentation;
using TempleApp.Shared.Model;

namespace TempleApp;

public class TempleProgram
{
    public void Start()
    {
        var renderer = new ItemRenderer();
        var items = new IItem[]
        {
            new SankaraStone { Position = new Position(0, 0) },
            new Key { Position = new Position(1, 0), Color = Color.Red },
            new PressurePlate { Position = new Position(2, 0) },
            new BoobyTrap { Position = new Position(3, 0), Damage = 1, DisappearsAfterUse = false },
            new BoobyTrap { Position = new Position(4, 0), Damage = 1, DisappearsAfterUse = true }
        };

        foreach (var item in items)
        {
            Console.Write(renderer.GetSymbol(item));
        }

        Console.WriteLine();
    }
}