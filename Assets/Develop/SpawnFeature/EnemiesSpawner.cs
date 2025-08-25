using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemiesSpawner : IDisposable
{
    private LevelConfig _levelConfig;
    private EnemyConfig _enemyConfig;
    private EnemiesUpdateService _enemyUpdateService;
    private EnemyFactory _enemyFactory;
    private MonoBehaviour _coroutineRunner;

    private Coroutine _process;

    public EnemiesSpawner(
        LevelConfig levelConfig,
        EnemyFactory enemyFactory,
        EnemyConfig enemyConfig,
        EnemiesUpdateService enemyUpdateService,
        MonoBehaviour coroutineRunner)
    {
        _levelConfig = levelConfig;
        _enemyFactory = enemyFactory;
        _enemyConfig = enemyConfig;
        _enemyUpdateService = enemyUpdateService;
        _coroutineRunner = coroutineRunner;

        _process = _coroutineRunner.StartCoroutine(ProcessSpawn());
    }

    public void Dispose() => _coroutineRunner.StopCoroutine(_process);

    private IEnumerator ProcessSpawn()
    {
        float time = 0f;

        Vector3 spawnPoint = _levelConfig.EnemySpawnPoints[Random.Range(0, _levelConfig.EnemySpawnPoints.Count)];
        Enemy enemy = _enemyFactory.GetEnemy(_enemyConfig, spawnPoint, _coroutineRunner);

        _enemyUpdateService.Add(enemy, () => enemy.IsDead);

        while (time < _levelConfig.TimeToSpawnEnemies)
        {
            time += Time.deltaTime;
            yield return null;
        }

        _process = _coroutineRunner.StartCoroutine(ProcessSpawn());
    }
}
