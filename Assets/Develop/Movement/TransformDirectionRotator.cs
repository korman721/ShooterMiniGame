using UnityEngine;

public class TransformDirectionRotator : DirectionRotator
{
    private Transform _transform;

    public TransformDirectionRotator(float rotationSpeed, Transform transform) : base(rotationSpeed)
    {
        _transform = transform;
    }

    public override Quaternion CurrentRotation => _transform.rotation;

    protected override void ApplyRotation(Quaternion rotation) => _transform.rotation = rotation;
}
