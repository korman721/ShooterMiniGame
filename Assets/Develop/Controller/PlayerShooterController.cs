public class PlayerShooterController : Controller
{
    private ICanShoot _shooter;
    private IInputKeyDown _input;

    public PlayerShooterController(ICanShoot shooter, IInputKeyDown input)
    {
        _shooter = shooter;
        _input = input;
    }

    private void OnPressedKey() => _shooter.Shoot(_shooter.Transform.forward);

    protected override void UpdateLogic(float deltaTime) => _input.Update();

    public override void Enable()
    {
        base.Enable();

        _input.PressedKey += OnPressedKey;
    }

    public override void Disable()
    {
        base.Disable();

        _input.PressedKey -= OnPressedKey;
    }
}
