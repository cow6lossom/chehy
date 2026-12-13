using System.Collections;
using Chahn._00.Scripts.Shop;
using Chahn._00.Scripts.BattleFeedback;
using Tyu.Scripts.Modules;
using Tyu.Scripts.Modules.Item;
using UnityEngine;

public class StageSceneContext : MonoBehaviour
{
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private AbstractBoss boss;
    [Tooltip("AbstractBoss를 상속하지 않는 보스가 플레이어 Transform을 받을 때 사용합니다.")]
    [SerializeField] private MonoBehaviour playerTransformReceiver;

    [Header("Scene Systems")]
    [Tooltip("이 씬의 PlaySystem 안에 있는 ShopFlowController를 연결합니다.")]
    [SerializeField] private ShopFlowController shopFlowController;
    [Tooltip("이 씬의 PlaySystem 안에 있는 PlayerDeathFlowController를 연결합니다.")]
    [SerializeField] private PlayerDeathFlowController playerDeathFlowController;
    [Tooltip("플레이어 스폰 직후 카메라를 플레이어 중앙에 배치할 전투 카메라 연출입니다.")]
    [SerializeField] private BossCombatPresentation combatPresentation;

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
        // GameSession은 DefaultExecutionOrder(-1000)으로 이 스크립트보다 먼저 Awake가 실행된다.
        // 따라서 스테이지 진입 시 싱글톤 Instance를 바로 받아 초기화한다.
        GameSession gameSession = GameSession.Instance;
        if (gameSession == null)
        {
            Debug.LogError(
                "StageSceneContext가 GameSession을 찾지 못해 스테이지를 초기화하지 못했습니다.",
                this);
            return;
        }

        gameSession.EnterStage(this);
    }

    public void Initialize(
        Player player,
        CurrencyWallet currencyWallet,
        PassiveManager passiveManager) //게임 session에서 부터 받는다 위 정보들
    {
        if (player == null || playerSpawnPoint == null)
        {
            Debug.LogError(
                $"StageSceneContext 초기화 실패: Player={player != null}, PlayerSpawnPoint={playerSpawnPoint != null}",
                this);
            return;
        }

        if (shopFlowController == null)
        {
            Debug.LogError(
                "StageSceneContext 초기화 실패: ShopFlowController가 연결되지 않았습니다.",
                this);
            return;
        }

        shopFlowController.Initialize(player, currencyWallet, passiveManager); //넘겨줌
        playerDeathFlowController?.Initialize(player);

        Transform playerTransform = player.transform;

        playerTransform.SetPositionAndRotation(
            playerSpawnPoint.position,
            playerSpawnPoint.rotation);

        // 씬에 저장된 카메라 위치가 아니라, 방금 배치한 플레이어를 첫 화면의 중앙으로 사용한다.
        combatPresentation?.PrepareStageEntry(playerTransform);

        player.gameObject.SetActive(true);

        if (boss != null)
            boss.Initialize(playerTransform);

        if (playerTransformReceiver is IPlayerTransformReceiver receiver)
            receiver.Initialize(playerTransform);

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
        StartCoroutine(CompleteBossDefeat());
    }

    private IEnumerator CompleteBossDefeat()
    {
        if (combatPresentation != null)
            {
                yield return combatPresentation.StartDefeatFreeze();
            yield return combatPresentation.PlayBossDefeat();
            }

        DropBossItem();

        if (stage == null)
        {
            Debug.LogError("보스 처치 흐름에 사용할 Stage가 연결되지 않았습니다.", this);
            yield break;
        }

        stage.Execute();
    }

    private void DropBossItem()
    {
        if (bossItemPrefab == null)
        {
            return;
        }

        if (playerItemHandler == null)
        {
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


