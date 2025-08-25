public class PlayerRotatableDirectionController : Controller
{
    IDirectionalRotatable _rotatable;
    IInputDirection _input;

    public PlayerRotatableDirectionController(IDirectionalRotatable rotatable, IInputDirection input)
    {
        _rotatable = rotatable;
        _input = input;
    }

    protected override void UpdateLogic(float deltaTime)
    {
        _input.Update();

        _rotatable.SetRotationDirection(_input.Direction);
    }
}
