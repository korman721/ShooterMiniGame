using UnityEngine;

public interface IDirectionalRotatable : IRotatable
{
    void SetRotationDirection(Vector3 inputDiraction);
}
