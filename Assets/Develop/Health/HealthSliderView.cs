using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthSliderView : MonoBehaviour, IInitializable, IDisposable
{
    [SerializeField] private Slider _slider;

    private IReadonlyReactiveVariable<float> _currentHealth;
    private float _maxHealth;

    public void Initialize()
    {
        IHealthView<float> health = GetComponentInParent<IHealthView<float>>();

        _currentHealth = health.CurrentHealth;
        _maxHealth = health.MaxHealth;

        _currentHealth.Changed += OnSliderViewUpdate;
    }

    public void Dispose() => _currentHealth.Changed -= OnSliderViewUpdate;

    private void OnSliderViewUpdate(float value) => _slider.value = _currentHealth.Value / _maxHealth;
}