using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class TitleMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    [Header("New Game")]
    [SerializeField] private BossProgressSO bossProgress;
    [SerializeField] private string tutorialSceneName = "KeyTutoScene";

    private void Awake()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }

    private void OnDestroy()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(StartGame);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(QuitGame);
    }

    private void StartGame()
    {
        bossProgress?.ResetProgress();

        if (string.IsNullOrWhiteSpace(tutorialSceneName))
        {
            Debug.LogError("튜토리얼 씬 이름이 설정되지 않았습니다.", this);
            return;
        }

        SceneManager.LoadScene(tutorialSceneName);
    }

    private void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        Debug.Log("빌드에서는 게임이 종료됩니다.", this);
#endif
    }
}
