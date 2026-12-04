using UnityEngine;

public class StageSceneContext : MonoBehaviour
{
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private AbstractBoss boss;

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

        Physics2D.SyncTransforms();
    }
}
