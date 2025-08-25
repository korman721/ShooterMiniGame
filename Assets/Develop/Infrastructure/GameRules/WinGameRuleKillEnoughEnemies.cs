using System;
using UnityEngine;

public class WinGameRuleKillEnoughEnemies : IGameRule, IDisposable
{
    public event Action GameRoolComplete;

    private int _diedEnemiesToWin;
    private int _enemiesDied;

    private IReadonlyReactiveList _enemyList;

    public WinGameRuleKillEnoughEnemies(IReadonlyReactiveList enemyList, int diedEnemiesToWin)
    {
        Debug.Log("If You Kill Enemies Count = " + diedEnemiesToWin + ", You Win");

        _enemyList = enemyList;
        _diedEnemiesToWin = diedEnemiesToWin;

        _enemyList.Removed += OnEnemyRemoved;
    }

    public void Dispose() => _enemyList.Removed -= OnEnemyRemoved;

    private void OnEnemyRemoved(int enemiesCount)
    {
        _enemiesDied++;

        Debug.Log($"Enemies killed {_enemiesDied}/{_diedEnemiesToWin}");

        if (_enemiesDied == _diedEnemiesToWin)
            GameRoolComplete?.Invoke();
    }
}
