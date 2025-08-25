public abstract class Controller
{
    private bool _isActive;

    public virtual void Enable() => _isActive = true;

    public virtual void Disable() => _isActive = false;

    public void Update(float deltaTime)
    {
        if (_isActive == false)
            return;

        UpdateLogic(deltaTime);
    }

    protected abstract void UpdateLogic(float deltaTime);
}
