using UnityEngine;

public class StageSceneContext : MonoBehaviour
{
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private AbstractBoss boss;
    [Tooltip("AbstractBoss를 상속하지 않는 보스가 플레이어 Transform을 받을 때 사용합니다.")]
    [SerializeField] private MonoBehaviour playerTransformReceiver;

    private void Start()
    {
        if (GameSession.Instance == null)
            return;
        
        GameSession.Instance.EnterStage(this);
    }

    public void Initialize(Transform player)
    {
        player.SetPositionAndRotation(
            playerSpawnPoint.position,
            playerSpawnPoint.rotation);

        player.gameObject.SetActive(true);

        if (boss != null)
            boss.Initialize(player);

        if (playerTransformReceiver is IPlayerTransformReceiver receiver)
            receiver.Initialize(player);

        Physics2D.SyncTransforms();
    }
}
