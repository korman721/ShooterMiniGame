using UnityEngine;

[CreateAssetMenu(menuName = "Configs/EnemyConfig", fileName = "EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    [field: SerializeField] public Enemy Prefab { get; private set; }
    [field: SerializeField] public float MoveSpeed { get; private set; } = 2;
    [field: SerializeField] public float RotationSpeed { get; private set; } = 900;
    [field: SerializeField] public float Health { get; private set; } = 30;
    [field: SerializeField] public float Damage { get; private set; } = 10;
    [field: SerializeField] public float TimeToChangeDirection { get; private set; } = 2;
}
