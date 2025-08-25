using UnityEngine;

public interface IMovable : ITransformable
{
    public Vector3 CurrentVelocity { get; }
}
