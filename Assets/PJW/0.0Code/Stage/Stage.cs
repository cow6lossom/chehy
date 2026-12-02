using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Stage : MonoBehaviour
{

    [SerializeField] private BossUIDataSO currentBoss;
    [SerializeField] private BossProgressSO bossProgress;
    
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
        OnNextStage?.Invoke();
        SceneManager.LoadScene(stageNum);
    }
    
}
