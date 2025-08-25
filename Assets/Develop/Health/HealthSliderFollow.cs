using UnityEngine;

public class HealthSliderFollow : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] RectTransform _healthBar;

    [SerializeField] private Vector3 _offset;

    void Update()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(_target.position);
        _healthBar.position = screenPos + _offset;
    }
}
