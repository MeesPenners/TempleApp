namespace TempleApp.Movement.Process;

public class MoveResult
{
    public MoveResultType Type { get; }
    public string Message { get; }
    public bool ShouldRender { get; }
    
    public MoveResult(MoveResultType type, string message, bool shouldRender)
    {
        Type = type;
        Message = message;
        ShouldRender = shouldRender;
    }
}