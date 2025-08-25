using UnityEngine;

[CreateAssetMenu(menuName = "Configs/MainCharacterConfig", fileName = "MainCharacterConfig")]
public class MainCharacterConfig : ScriptableObject
{
    [field: SerializeField] public MainCharacter Prefab { get; private set; }
    [field: SerializeField] public float MoveSpeed { get; private set; } = 6;
    [field: SerializeField] public float RotationSpeed { get; private set; } = 900;
    [field: SerializeField] public float Health { get; private set; } = 100;
}
