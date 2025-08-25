using UnityEngine;

public interface IRotatable : ITransformable
{
    Quaternion CurrentRotation { get; }
}
