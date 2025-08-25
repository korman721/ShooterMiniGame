using UnityEngine;

public interface ICanShoot : ITransformable
{
    void Shoot(Vector3 direction);
}
