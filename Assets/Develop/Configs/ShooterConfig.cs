using UnityEngine;

[CreateAssetMenu(menuName = "Configs/ShooterConfig", fileName = "ShooterConfig")]
public class ShooterConfig : ScriptableObject
{
    [field: SerializeField] public Rigidbody Prefab { get; private set; }
    [field: SerializeField] public float BulletForce { get; private set; } = 10;
}
