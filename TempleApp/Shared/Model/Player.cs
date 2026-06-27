namespace TempleApp.Shared.Model;

public class Player
{
    public int Lives { get; private set; }
    public Position Position { get; private set; }

    private int _stoneCount;
    private readonly List<Color> _keyColors = new();

    public Player(int lives, Position startPosition)
    {
        Lives = lives;
        Position = startPosition;
    }
    
    public void MoveTo(Position position)
    {
        Position = position;
    }
    
    public void TakeDamage(int amount)
    {
        Lives -= amount;
    }

    public void CollectStone()
    {
        _stoneCount++;
    }
    
    public int StoneCount()
    {
        return _stoneCount;
    }

    public void AddKey(Color color)
    {
        _keyColors.Add(color);
    }
    
    public bool HasKey(Color color)
    {
        return _keyColors.Contains(color);
    }
}