public class PlayerMovementDirectionController : Controller
{
    private IDirectionalMovable _movable;
    private IInputDirection _input;

    public PlayerMovementDirectionController(IDirectionalMovable movable, IInputDirection input)
    {
        _movable = movable;
        _input = input;
    }

    protected override void UpdateLogic(float deltaTime)
    {
        _input.Update();

        _movable.SetInputDirection(_input.Direction);
    }
}
