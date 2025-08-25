using System;
using UnityEngine;

public class MainCharacter : MonoDestroyable, IMainHero, IDirectionalMovable, IDirectionalRotatable, ICanShoot, ITakeDamage, IHealthView<float>
{
    [SerializeField] private Transform _shootPosition;

    private DirectionalMover _mover;
    private DirectionRotator _rotator;
    private ShooterTool _shooterTool;
    private Health _health;

    public void Initialize(
        DirectionalMover mover, 
        DirectionRotator rotator,
        ShooterTool shooterTool,
        Health health)
    {
        _mover = mover;
        _rotator = rotator;
        _shooterTool = shooterTool;
        _health = health;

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

    public Vector3 CurrentVelocity => _mover.CurrentVelocity;

    public Quaternion CurrentRotation => _rotator.CurrentRotation;

    public Transform ShootPosition => _shootPosition;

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

    public void Shoot(Vector3 direction) =>
        _shooterTool.Shoot(direction);

    public void TakeDamage(float value) => _health.Remove(value);
}
