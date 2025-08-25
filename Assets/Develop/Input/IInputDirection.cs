using UnityEngine;

public interface IInputDirection : IUpdateInput
{
    Vector3 Direction { get; }
}
