using UnityEngine;

public class MonoBulletShooterTool : ShooterTool
{
    private Rigidbody _bulletPrefab;

    public MonoBulletShooterTool(
        Transform shootPosition, 
        float bulletForce,
        Rigidbody bullet) : base(shootPosition, bulletForce)
    {
        _bulletPrefab = bullet;
    }

    public override void Shoot(Vector3 direction)
    {
        Rigidbody bullet = Object.Instantiate(_bulletPrefab, ShootPosition, Quaternion.identity, null);

        bullet.AddForce(direction * _bulletForce, ForceMode.Impulse);
    }
}
