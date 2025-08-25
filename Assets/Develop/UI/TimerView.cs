using TMPro;
using UnityEngine;

public class TimerView : MonoBehaviour
{
    [SerializeField] private GameObject _timerWindow;
        
    [SerializeField] private TMP_Text _timerView;

    private Timer _timer;

    public void Initialize(Timer timer) => _timer = timer;

    public void Show() => _timerWindow.SetActive(true);

    public void Hide() => _timerWindow.SetActive(false);

    private void Update()
    {
        if (_timer != null)
            _timerView.text = _timer.CurrentTime.ToString("0.00");
    }
}
