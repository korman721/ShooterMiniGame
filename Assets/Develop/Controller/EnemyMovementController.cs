using System.Collections;
using UnityEngine;

public class EnemyMovementController : Controller
{
    private float _timeToChangeDirection;

    private IDirectionalMovable _movable;
    MonoDestroyable _destoyable;

    private MonoBehaviour _coroutineRunner;
    private Coroutine _process;

    private Vector3 _randomPositionAroundEnemy;

    public EnemyMovementController(
        IDirectionalMovable movable,
        MonoDestroyable destroyable, 
        MonoBehaviour coroutineRunner, 
        float timeToChangeDirection)
    {
        _movable = movable;
        _coroutineRunner = coroutineRunner;
        _destoyable = destroyable;
        _timeToChangeDirection = timeToChangeDirection;

        _randomPositionAroundEnemy = GetRandomDirection();
    }

    protected override void UpdateLogic(float deltaTime)
    {
        _movable.SetInputDirection(_randomPositionAroundEnemy);

        if (_process == null)
            _process = _coroutineRunner.StartCoroutine(TimerProcess());
    }

    private IEnumerator TimerProcess()
    {
        float currentTime = 0f;

        while (currentTime < _timeToChangeDirection)
        {
            currentTime += Time.deltaTime;
            yield return null;
        }

        if (_destoyable.IsDead)
            yield break;

        _randomPositionAroundEnemy = GetRandomDirection();

        _process = null;
    }

    private Vector3 GetRandomDirection()
    {
        Vector2 positionInCircle = Random.insideUnitCircle;
        Vector3 randomPositionAroundEnemy = new Vector3(
            _movable.Transform.position.x + positionInCircle.x,
            0,
            _movable.Transform.position.z + positionInCircle.y);

        return (randomPositionAroundEnemy - _movable.Transform.position).normalized;
    }
}
