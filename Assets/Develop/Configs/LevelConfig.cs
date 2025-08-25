using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Configs/LevelConfig", fileName = "LevelConfig")]
public class LevelConfig : ScriptableObject
{
    [field: SerializeField] public Vector3 MainCharacterSpawnPoint { get; private set; }
    [field: SerializeField] public List<Vector3> EnemySpawnPoints { get; private set; }
    [field: SerializeField] public TimerView WinTimer { get; private set; }
    [field: SerializeField] public float TimeToSpawnEnemies { get; private set; } = 2f;
    [field: SerializeField] public float TimeToWinMainCharacter { get; private set; } = 60f;
    [field: SerializeField] public int EnemiesSpawnedToLoss { get; private set; } = 5;
    [field: SerializeField] public int EnemiesKilledToWin { get; private set; } = 10;
}
