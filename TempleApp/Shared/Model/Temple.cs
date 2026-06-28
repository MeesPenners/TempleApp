namespace TempleApp.Shared.Model;

public class Temple
{
    private readonly List<Room> _rooms = new();
    
    public Room StartRoom { get; private set; }

    public Temple(IEnumerable<Room> rooms, Room startRoom)
    {
        _rooms = rooms.ToList();
        StartRoom = startRoom;  
    }

    public Room GetRoom(int id)
    {
        return _rooms.First(room => room.Id == id);
    }
}