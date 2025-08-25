using System;
using System.Collections.Generic;

public class ControllersUpdateService
{
    private List<ControllerToRemove> _controllers = new();

    public void Add(Controller controller, Func<bool> removeReason) 
        => _controllers.Add(new ControllerToRemove(controller, removeReason));

    public void Update(float deltaTime)
    {
        _controllers.RemoveAll(item => item.RemoveReason.Invoke());

        foreach (ControllerToRemove item in _controllers)
            item.Controller.Update(deltaTime);
    }

    private class ControllerToRemove
    {
        private Controller _controller;
        private Func<bool> _removeReason;

        public ControllerToRemove(Controller controller, Func<bool> removeReason)
        {
            _controller = controller;
            _removeReason = removeReason;
        }

        public Controller Controller => _controller;
        public Func<bool> RemoveReason => _removeReason;
    }
}
