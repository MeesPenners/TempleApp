namespace TempleApp.Shared.Model;

public interface IDoor
{
    bool CanPass(Player player, Room room);

    void OnPlayerPassed(Player player, Room room);
}