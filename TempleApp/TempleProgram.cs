using System.Text;
using TempleApp.Items.Model;
using TempleApp.Items.Model.Items;
using TempleApp.Items.Presentation;
using TempleApp.Shared.Model;
using TempleApp.LevelLoading.Process;
using TempleApp.LevelLoading.Data;
using TempleApp.Movement.Presentation;
using TempleApp.Movement.Process;
using TempleApp.Rendering.Presentation;
using TempleApp.Rendering.Process;
using TempleApp.Shared.Process;

namespace TempleApp;

public class TempleProgram
{
    private const string LevelFileName = "TempleOfDoom.json";

    public IGameMaster? GameMaster { get; private set; }

    public void Start()
    {
        Console.OutputEncoding = Encoding.UTF8;
        
        LevelService levelService = new LevelService(
            new FileReader(),
            new JsonParser());
        
        string path = ResolveLevelPath();
        
        GameState gameState = levelService.LoadGameState(path);
        
        PlayerInputHandler inputHandler = new PlayerInputHandler();
        MovementService movementService = new MovementService();
        
        ConsoleRenderer consoleRenderer = new ConsoleRenderer();
        RenderService renderService = new RenderService();
        IRemoteConnection remoteConnection = new NullRemoteConnection();
        GameMasterService gameMasterService = new GameMasterService(gameState, renderService);
        GameMaster = new GameMasterProxy(gameMasterService, remoteConnection);
        
        renderService.Subscribe(new ConsoleRenderObserver(consoleRenderer));
        renderService.Subscribe(new SpectatorObserver());
        renderService.Subscribe(new RemoteSpectatorObserver(remoteConnection));
        
        GameLoop gameLoop = new GameLoop(
            gameState,
            inputHandler,
            movementService,
            renderService);

        gameLoop.Run();
    }

    private static string ResolveLevelPath()
    {
        string[] candidatePaths =
        [
            Path.Combine(AppContext.BaseDirectory, LevelFileName),
            Path.Combine(Directory.GetCurrentDirectory(), LevelFileName)
        ];

        string? path = candidatePaths.FirstOrDefault(File.Exists);

        if (path != null)
        {
            return path;
        }

        throw new FileNotFoundException(
            $"Could not find '{LevelFileName}'. Searched: {string.Join(", ", candidatePaths)}",
            candidatePaths[0]);
    }
}
