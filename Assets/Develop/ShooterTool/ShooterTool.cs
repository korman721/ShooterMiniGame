using UnityEngine;

public abstract class ShooterTool
{
    private Transform _shootPosition;

    protected float _bulletForce;

    protected ShooterTool(Transform shootPosition, float bulletForce)
    {
        _shootPosition = shootPosition;
        _bulletForce = bulletForce;
    }

    protected Vector3 ShootPosition => _shootPosition.position;

    public abstract void Shoot(Vector3 direction);
}
