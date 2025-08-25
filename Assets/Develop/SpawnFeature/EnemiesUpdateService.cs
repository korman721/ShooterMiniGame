using System;
using UnityEngine;

public class EnemiesUpdateService
{
    private ReactiveList<EnemyToRemove> _enemies = new ReactiveList<EnemyToRemove>();

    public void Add(Enemy enemy, Func<bool> removeReason)
    {
        _enemies.Add(new EnemyToRemove(enemy, removeReason));
        Debug.Log("Enemies In Arena = " + _enemies.Items.Count);
    }

    public void Update(float deltaTime)
    {
        for (int i = _enemies.Items.Count - 1; i >= 0; i--)
            if (_enemies.Items[i].RemoveReason.Invoke())
            {
                _enemies.Remove(_enemies.Items[i]);
                Debug.Log("Enemies In Arena = " + _enemies.Items.Count);
            }
    }

    public IReadonlyReactiveList Enemies => _enemies;

    private class EnemyToRemove
    {
        private Enemy _enemy;
        private Func<bool> _removeReason;

        public EnemyToRemove(Enemy enemy, Func<bool> removeReason)
        {
            _enemy = enemy;
            _removeReason = removeReason;
        }

        public Enemy Enemy => _enemy;
        public Func<bool> RemoveReason => _removeReason;
    }
}
