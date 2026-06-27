using TempleApp.Shared.Model;
using TempleApp.Movement.Process;
using TempleApp.Rendering.Process;
namespace TempleApp.Shared.Process;

public class GameLoop
{
    private readonly GameState _gameState;
    private readonly PlayerInputHandler _inputHandler;
    private readonly MovemntService _movementService;
    private readonly RenderService _renderService;

    private bool _isRunning = true;

    public GameLoop(
        GameState gameState,
        PlayerInputHandler inputHandler,
        MovemntService movementService,
        RenderService renderService)
    {
        _gameState = gameState;
        _inputHandler = inputHandler;
        _movementService = movementService;
        _renderService = renderService;
    }

    public void Run()
    {
        Render("Game started.", true);

        while (_isRunning)
        {
            Direction direction = _inputHandler.ReadDirection();
            MoveResult result = _movementService.TryMove(_gameState, direction);
            GameUpdate update = CreateGameUpdate(result);

            if (update.ShouldRender)
            {
                _renderService.NotifyAll(update);
            }

            if (_gameState.IsWon())
            {
                Render("You won! You collected all the Sankara stones!", true);
                _isRunning = false;
            }
            
            if (_gameState.IsLost())
            {
                Render("You lost! You have no more lives left!", true);
                _isRunning = false;
            }
        }
    }

    private GameUpdate CreateGameUpdate(MoveResult result)
    {
        return new GameUpdate(
            _gameState.CurrentRoom,
            _gameState.Player,
            result.Message,
            result.ShouldRender
        );
    }
    
    private void Render(string message, bool shouldRender)
    {
        GameUpdate update = new GameUpdate(
            _gameState.CurrentRoom,
            _gameState.Player,
            message,
            shouldRender);
        
        _renderService.NotifyAll(update);
    }

}