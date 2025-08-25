using UnityEngine;

public class MovableView : MonoBehaviour, IInitializable
{
    private readonly int IsRunningKey = Animator.StringToHash("IsRunning");

    [SerializeField] private Animator _animator;

    private IMovable _movable;

    public void Initialize()
    {
        _movable = GetComponentInParent<IMovable>();
    }

    private void Update()
    {
        if (_movable.CurrentVelocity.magnitude > 0.05f)
            _animator.SetBool(IsRunningKey, true);
        else
            _animator.SetBool(IsRunningKey, false);
    }
}
