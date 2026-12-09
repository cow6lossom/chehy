using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeathFlowController : MonoBehaviour
{
    private Player player;
    private bool isProcessingDeath;

    private void Start()
    {
        player = GameSession.Instance.player;

        if (player != null)
            player.OnDeath += HandlePlayerDeath;
    }

    private void OnDestroy()
    {
        if (player != null)
            player.OnDeath -= HandlePlayerDeath;
    }

    private void HandlePlayerDeath()
    {
        if (isProcessingDeath)
            return;

        isProcessingDeath = true;

        StartCoroutine(RestartRoutine());
    }

    private IEnumerator RestartRoutine()
    {
        // Player의 사망 처리가 끝날 때까지 한 프레임 대기
        yield return null;
        
        int deathCount =
            PlayerDeadCountManger.instance.count;

        if (deathCount >= 4)
        {
            RestartEntireGame();
            yield break;
        }

        GameSession.Instance.CurrencyWallet.LoseHalfCoins();
        RestartCurrentBattle();
    }

    private void RestartCurrentBattle()
    {
        player.ResetForRetry();

        Scene currentScene =
            SceneManager.GetActiveScene();

        SceneManager.LoadScene(
            currentScene.buildIndex);
    }

    private void RestartEntireGame()
    {
        PlayerDeadCountManger.instance.count = 0;
        PlayerPrefs.SetInt("Count", 0);
        

        
        GameSession.Instance.ResetRun();

        SceneManager.LoadScene("TitleScene(0)");
    }
}
