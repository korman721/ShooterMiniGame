using UnityEngine;

public class RigidbodyDirectionalMover : DirectionalMover
{
    private Rigidbody _rigidbody;

    public RigidbodyDirectionalMover(float moveSpeed, Rigidbody rigidbody) : base(moveSpeed)
    {
        _rigidbody = rigidbody;
    }

    public override void Update(float deltaTime) => _rigidbody.velocity = CurrentVelocity;
}