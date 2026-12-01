using UnityEngine;
using UnityEngine.SceneManagement;

public class Stage : MonoBehaviour
{
    [SerializeField] private int stageNum;

    [SerializeField] private BossUIDataSO currentBoss;
    [SerializeField] private BossProgressSO bossProgress;
    
    public bool IsCleared { get; private set; }
    

    public delegate void isGameOverHandler();

    public event isGameOverHandler GameWinHandler;
    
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

    public void ChangeStage()
    {
        SceneManager.LoadScene(stageNum);
    }
    
}
