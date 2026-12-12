using UnityEngine;

[CreateAssetMenu(fileName = "BossUIDataSO", menuName = "SO/BossUIDataSO")]

public class BossUIDataSO : ScriptableObject
{
    [field: SerializeField] public string BossName { get; private set; }
    [field: SerializeField, Min(0)] public int BossId { get; private set; }
    [field: SerializeField] public string BossDescription { get; private set; }
    [field: SerializeField] public Sprite BossPortrait { get; private set; }
    [field: SerializeField] public Sprite SecondaryPortrait { get; private set; }
    [field: SerializeField] public int SceneId { get; private set; }
}
