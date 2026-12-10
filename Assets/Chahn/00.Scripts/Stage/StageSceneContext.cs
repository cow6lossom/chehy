using Tyu.Scripts.Modules;
using Tyu.Scripts.Modules.Item;
using UnityEngine;

public class StageSceneContext : MonoBehaviour
{
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private AbstractBoss boss;
    [Tooltip("AbstractBoss를 상속하지 않는 보스가 플레이어 Transform을 받을 때 사용합니다.")]
    [SerializeField] private MonoBehaviour playerTransformReceiver;

    [Header("Boss Clear Flow")]
    [Tooltip("보스의 IHealthHavable 구현 컴포넌트를 연결합니다.")]
    [SerializeField] private MonoBehaviour bossHealthProvider;
    [SerializeField] private Stage stage;
    [SerializeField] private ItemInteractable bossItemPrefab;
    [SerializeField] private Transform itemDropPoint;

    private HealthModule bossHealthModule;
    private ItemHandler playerItemHandler;
    private bool isBossDefeatProcessed;

    private void OnEnable()
    {
        BindBossDeathEvent();
    }

    private void OnDisable()
    {
        UnbindBossDeathEvent();
    }

    private void Start()
    {
        if (GameSession.Instance == null)
            return;
        
        GameSession.Instance.EnterStage(this);
    }

    public void Initialize(Transform player)
    {
        if (player == null || playerSpawnPoint == null)
        {
            Debug.LogError("플레이어 또는 PlayerSpawnPoint가 연결되지 않았습니다.", this);
            return;
        }

        player.SetPositionAndRotation(
            playerSpawnPoint.position,
            playerSpawnPoint.rotation);

        player.gameObject.SetActive(true);

        if (boss != null)
            boss.Initialize(player);

        if (playerTransformReceiver is IPlayerTransformReceiver receiver)
            receiver.Initialize(player);

        playerItemHandler = player.GetComponentInChildren<ItemHandler>(true);

        Physics2D.SyncTransforms();
    }

    private void BindBossDeathEvent()
    {
        if (bossHealthProvider == null)
            return;

        if (bossHealthProvider is not IHealthHavable healthProvider)
        {
            Debug.LogError(
                $"{bossHealthProvider.name}은(는) IHealthHavable을 구현하지 않았습니다.",
                this);
            return;
        }

        bossHealthModule = healthProvider.GetHealthModule();

        if (bossHealthModule == null)
        {
            Debug.LogError("보스 HealthModule을 가져오지 못했습니다.", this);
            return;
        }

        bossHealthModule.OnDeath -= HandleBossDefeated;
        bossHealthModule.OnDeath += HandleBossDefeated;
    }

    private void UnbindBossDeathEvent()
    {
        if (bossHealthModule != null)
            bossHealthModule.OnDeath -= HandleBossDefeated;
    }

    private void HandleBossDefeated()
    {
        if (isBossDefeatProcessed)
            return;

        isBossDefeatProcessed = true;

        DropBossItem();

        if (stage == null)
        {
            Debug.LogError("보스 처치 흐름에 사용할 Stage가 연결되지 않았습니다.", this);
            return;
        }

        stage.Execute();
    }

    private void DropBossItem()
    {
        if (bossItemPrefab == null)
        {
            Debug.LogError("보스가 드롭할 아이템 프리팹이 연결되지 않았습니다.", this);
            return;
        }

        if (playerItemHandler == null)
        {
            Debug.LogError("플레이어의 ItemHandler를 찾지 못했습니다.", this);
            return;
        }

        Vector3 dropPosition = itemDropPoint != null
            ? itemDropPoint.position
            : transform.position;

        ItemInteractable droppedItem = Instantiate(
            bossItemPrefab,
            dropPosition,
            Quaternion.identity);

        droppedItem.Initialize(playerItemHandler);
    }
}
