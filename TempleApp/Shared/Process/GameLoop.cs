using TempleApp.Shared.Model;
using TempleApp.Movement.Process;
using TempleApp.Movement.Presentation;
using TempleApp.Rendering.Process;
namespace TempleApp.Shared.Process;

public class GameLoop
{
    private readonly GameState _gameState;
    private readonly PlayerInputHandler _inputHandler;
    private readonly MovementService _movementService;
    private readonly RenderService _renderService;

    private bool _isRunning = true;

    public GameLoop(
        GameState gameState,
        PlayerInputHandler inputHandler,
        MovementService movementService,
        RenderService renderService)
    {
        _gameState = gameState;
        _inputHandler = inputHandler;
        _movementService = movementService;
        _renderService = renderService;
    }

    public void Run()
    {
        string message = "Use arrow keys to move.";

        while (_isRunning)
        {
            Render(message, true);
            Direction direction = _inputHandler.ReadDirection();
            MoveResult result = _movementService.TryMove(_gameState, direction);
            message = result.Message;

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