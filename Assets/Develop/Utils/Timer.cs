using System;
using System.Collections;
using UnityEngine;

public class Timer
{
    public event Action Ended;

    private float _idelTime;
    private float _currentTime;

    private MonoBehaviour _coroutineRunner;
    private Coroutine _process;  

    public Timer(float time, MonoBehaviour coroutineRunner)
    {
        _idelTime = time;
        _coroutineRunner = coroutineRunner;
    }

    public float CurrentTime => _currentTime;

    public bool IsRunning => _process != null;

    public void Start()
    {
        if (_process == null)
        {
            _currentTime = _idelTime;
            _process = _coroutineRunner.StartCoroutine(Process());
        }
    }

    public void Stop()
    {
        _coroutineRunner.StopCoroutine(Process());
        _currentTime = _idelTime;
    }

    private IEnumerator Process()
    {
        while (_currentTime > 0)
        {
            _currentTime -= Time.deltaTime;
            yield return null;
        }

        Ended?.Invoke();

        _process = null;
    }
}
