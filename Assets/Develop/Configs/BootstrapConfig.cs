using UnityEngine;

[CreateAssetMenu(menuName = "Configs/BootstrapConfig", fileName = "BootstrapConfig")]
public class BootstrapConfig : ScriptableObject
{
    [field: SerializeField] public LoadingWindow LoadingWindow {  get; private set; }
    [field: SerializeField] public string LevelName {  get; private set; }
    [field: SerializeField] public string GameEndSceneName {  get; private set; }
}
