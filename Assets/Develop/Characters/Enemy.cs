using System;
using UnityEngine;

public class Enemy : MonoDestroyable, IDirectionalMovable, IDirectionalRotatable, ITakeDamage, IHealthView<float>
{
    private DirectionalMover _mover;
    private DirectionRotator _rotator;
    private Health _health;
    private float _damage;

    public void Initialize(
        DirectionalMover mover,
        DirectionRotator rotator,
        Health health,
        float damage)
    {
        _mover = mover;
        _rotator = rotator;
        _health = health;
        _damage = damage;

        _health.IsDead += OnDeath;

        foreach (IInitializable initializable in GetComponentsInChildren<IInitializable>())
            initializable.Initialize();
    }

    private void OnDeath() => Destroy(gameObject);

    private void OnDestroy()
    {
        foreach (IDisposable disposable in GetComponentsInChildren<IDisposable>())
            disposable.Dispose();

        Destroyed();

        _health.IsDead -= OnDeath;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.GetComponent<IMainHero>() != null)
            collision.collider.GetComponent<ITakeDamage>().TakeDamage(_damage);
    }

    public Vector3 CurrentVelocity => _mover.CurrentVelocity;

    public Quaternion CurrentRotation => _rotator.CurrentRotation;

    public Transform Transform => transform;

    public IReadonlyReactiveVariable<float> CurrentHealth => _health.CurrentHealth;

    public float MaxHealth => _health.MaxHealth;

    private void Update()
    {
        _mover.Update(Time.deltaTime);
        _rotator.Update(Time.deltaTime);
    }

    public void SetInputDirection(Vector3 inputDirection)
        => _mover.SetInputDirection(inputDirection);

    public void SetRotationDirection(Vector3 inputDiraction)
        => _rotator.SetInputDirection(inputDiraction);

    public void TakeDamage(float value) => _health.Remove(value);
}
