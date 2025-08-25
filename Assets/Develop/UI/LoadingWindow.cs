using UnityEngine;
using UnityEngine.UI;

public class LoadingWindow : MonoBehaviour
{
    [SerializeField] private GameObject _window;

    [SerializeField] private Image _image;
    [SerializeField] private float _rotationSpeed;

    private void Update() => _image.transform.Rotate(Vector3.forward * _rotationSpeed * Time.deltaTime);

    public void Show() => _window.SetActive(true);

    public void Hide() => _window.SetActive(false);
}
