using UnityEngine;

public interface IDirectionalMovable : IMovable
{
    void SetInputDirection(Vector3 direction); 
}
