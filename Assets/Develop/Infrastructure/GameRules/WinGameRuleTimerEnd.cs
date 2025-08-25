using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class WinGameRuleTimerEnd : IGameRule, IDisposable
{
    public event Action GameRoolComplete;

    private Timer _timer;
    private TimerView _timerView;

    public WinGameRuleTimerEnd(
        float timeToTimer,
        MonoBehaviour timerRunner,
        TimerView timerViewPrefab,
        Canvas mainCanvas)
    {
        Debug.Log("If Timer Ended, You Win");

        _timer = new Timer(timeToTimer, timerRunner);
        _timerView = Object.Instantiate(timerViewPrefab, mainCanvas.transform);

        _timer.Ended += OnTimerEnded;

        _timer.Start();
        _timerView.Initialize(_timer);
        _timerView.Show();
    }

    public void Dispose()
    {
        _timer.Ended -= OnTimerEnded;
        _timer.Stop();
        _timerView.Hide();
    }

    private void OnTimerEnded() => GameRoolComplete?.Invoke();
}
