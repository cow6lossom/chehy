using Tyu.Scripts;
using UnityEngine;

[DefaultExecutionOrder(-1000)] //가장 먼저 실행될수 있게
public class GameSession : MonoSingleton<GameSession>
{
    [field: SerializeField]
    public CurrencyWallet CurrencyWallet { get; private set; }

    [field: SerializeField]
    public PassiveManager PassiveManager { get; private set; }
    
    [field: SerializeField]
    public Player player { get; private set; }
    
    [field: SerializeField] public BossProgressSO BossProgress { get; private set; }

    private void Awake()
    {
        if (!MakeSingleton())
            return;

        DontDestroyOnLoad(gameObject);
    }
    
    public void EnterStage(StageSceneContext stageContext)
    {
        if (stageContext == null)
        {
            Debug.LogError("GameSession.EnterStage에 StageSceneContext가 전달되지 않았습니다.", this);
            return;
        }

        if (player == null || CurrencyWallet == null || PassiveManager == null)
        {
            Debug.LogError(
                $"GameSession 스테이지 초기화 실패: " +
                $"Player={player != null}, CurrencyWallet={CurrencyWallet != null}, " +
                $"PassiveManager={PassiveManager != null}",
                this);
            return;
        }

        stageContext.Initialize(player, CurrencyWallet, PassiveManager);
    }

    public void ResetRun()
    {
        if (PlayerDeadCountManger.instance != null)
            PlayerDeadCountManger.instance.ResetCount();

        BossProgress?.ResetProgress();
        PassiveManager?.ResetPassives();
        CurrencyWallet?.ResetWallet();

        if (player != null)
        {
            player.ResetForNewRun();
            player.gameObject.SetActive(false);
        }
    }
    
}
