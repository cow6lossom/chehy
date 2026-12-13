using UnityEngine;

[CreateAssetMenu(fileName = "BossUIDataSO", menuName = "SO/BossUIDataSO")]

public class BossUIDataSO : ScriptableObject
{
    [field: SerializeField] public string BossName { get; private set; }
    [field: SerializeField] public Sprite BossNameSprite { get; private set; }
    [field: SerializeField, Min(0)] public int BossId { get; private set; }
    [field: SerializeField] public string BossDescription { get; private set; }
    [field: SerializeField] public Sprite BossPortrait { get; private set; }
    [field: SerializeField] public int SceneId { get; private set; }
    [field: SerializeField, Tooltip("보스 선택 화면에서 이 보스를 골랐을 때 뒤에 깔 전투 맵")]
    public Texture2D SelectionMap { get; private set; }
    [field: SerializeField, Tooltip("맵 텍스처에서 쓸 영역(px, 왼쪽 아래 기준). 크기가 0이면 전체")]
    public RectInt SelectionMapArea { get; private set; }
}
