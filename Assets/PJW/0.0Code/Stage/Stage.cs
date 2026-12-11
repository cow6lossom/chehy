using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Stage : MonoBehaviour
{

    [SerializeField] private BossUIDataSO currentBoss;
    [SerializeField] private BossProgressSO bossProgress;
    
    [SerializeField] private Tyu.Scripts.Modules.HealthModule bossHealth;
    public BossUIDataSO CurrentBoss => currentBoss;
    public event Action BossDefeated;

    private void OnEnable()
    {
        if (bossHealth != null)
            bossHealth.OnDeath += Execute;
    }

    private void OnDisable()
    {
        if (bossHealth != null)
            bossHealth.OnDeath -= Execute;
    }

    private bool rewardPending;
    public bool IsCleared { get; private set; }
    

    public delegate void isGameOverHandler();

    public event isGameOverHandler GameWinHandler;
    public event Action OnNextStage;
    public void Execute()
    {
        if (IsCleared) return;

        if (currentBoss == null || bossProgress == null)
        {
            return;
        }
        
        IsCleared = true;
        
        bossProgress.MarkBossDefeated(currentBoss.BossId);
        rewardPending = BossDefeated != null;
        if (rewardPending)
            BossDefeated.Invoke();
        else
            GameWinHandler?.Invoke();
    }

    public void FinishReward()
    {
        if (!rewardPending) return;
        rewardPending = false;
        GameWinHandler?.Invoke();
    }

    public void OpenBook()
    {
        //애니매이션?
    }

    public void CloseBook()
    {
        //애니매이션?
    }

    public void ChangeStage(int stageNum)
    {
        if (rewardPending) return;
        OnNextStage?.Invoke();
        SceneManager.LoadScene(stageNum);
    }
    
}
