using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _bulletDamage;
    [SerializeField] private float _timeToDestroy;

    private void OnCollisionEnter(Collision collision)
    {
        ITakeDamage damagable = collision.collider.GetComponent<ITakeDamage>();

        if (damagable != null)
        {
            damagable.TakeDamage(_bulletDamage);
            Destroy(gameObject);
        }
        else
            Destroy(gameObject);
    }
}
