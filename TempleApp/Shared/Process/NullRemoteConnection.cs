namespace TempleApp.Shared.Process;

/// <summary>
/// Default placeholder connection used until a real communication module is plugged in.
/// </summary>
public class NullRemoteConnection : IRemoteConnection
{
    public void Send(string command)
    {
        // 
    }

    public void SendUpdate(GameUpdate update)
    {
        // Intentionally left blank.
    }
}

