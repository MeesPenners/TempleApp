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
    /// <summary>
    /// Exposes the prepared game-master API for future remote modules.
    /// </summary>
    public IGameMaster? GameMaster { get; private set; }

    public void Start()
    {
        LevelService levelService = new LevelService(
            new FileReader(),
            new JsonParser());
        
        string path = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..", 
                "..", 
                "..", 
                "..", 
                "TempleOfDoom.json")
            );
        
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
}
