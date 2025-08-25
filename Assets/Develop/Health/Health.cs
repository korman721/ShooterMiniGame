using System;
using UnityEngine;

public class Health
{
    public Action IsDead;

    private ReactiveVariable<float> _currentHealth;

    public Health(float maxHealth)
    {
        MaxHealth = maxHealth;

        _currentHealth = new ReactiveVariable<float>(maxHealth);
    }

    public float MaxHealth { get; private set; }

    public IReadonlyReactiveVariable<float> CurrentHealth => _currentHealth;

    public void Add(float value)
    {
        if (value < 0)
            return;

        _currentHealth.Value = Mathf.Clamp(_currentHealth.Value + value, 0, MaxHealth);
    }

    public void Remove(float value)
    {
        if (value < 0)
            return;

        _currentHealth.Value = Mathf.Clamp(_currentHealth.Value - value, 0, MaxHealth);

        if (_currentHealth.Value == 0)
            IsDead?.Invoke();
    }
}
