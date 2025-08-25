using System;
using UnityEngine;

public class LossGameRuleEnemiesToMuch : IGameRule, IDisposable
{
    public event Action GameRoolComplete;

    private int _enemiesSpawnedToLoss;

    private IReadonlyReactiveList _enemyList;

    public LossGameRuleEnemiesToMuch(int enemiesSpawnedToLoss, IReadonlyReactiveList enemyList)
    {
        Debug.Log("If Spawned Enemies Count = " + enemiesSpawnedToLoss + ", You Loss");

        _enemiesSpawnedToLoss = enemiesSpawnedToLoss;
        _enemyList = enemyList;

        _enemyList.Added += OnEnemiesAdded;
    }

    public void Dispose() => _enemyList.Added -= OnEnemiesAdded;

    private void OnEnemiesAdded(int enemiesCount)
    {
        if (_enemiesSpawnedToLoss == enemiesCount)
            GameRoolComplete?.Invoke();
    }
}
