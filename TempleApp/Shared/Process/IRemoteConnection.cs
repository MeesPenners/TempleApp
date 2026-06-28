namespace TempleApp.Shared.Process;
public interface IRemoteConnection
{
    void Send(string command);
    void SendUpdate(GameUpdate update);
}

