using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chahn._00.Scripts.Tutorial
{
    public sealed class TutorialSceneController : MonoBehaviour
    {
        [Header("Tutorial Data")]
        [SerializeField] private TutorialDataSO[] tutorialSteps;

        [Header("Guide UI Only")]
        [SerializeField] private GameObject tutorialRoot;
        [SerializeField] private TMP_Text stepText;
        [SerializeField] private TMP_Text questText;
        [SerializeField] private TMP_Text guideText;

        [Header("World Objects")]
        [SerializeField] private TutorialPlayerController tutorialPlayer;
        [SerializeField] private Transform destination;
        [SerializeField] private GameObject destinationMarker;
        [SerializeField] private Transform item;
        [SerializeField] private GameObject itemWorldObject;
        [SerializeField, Min(0.1f)] private float itemInteractionRadius = 1.2f;
        [SerializeField] private Transform spawnPoint;

        [Header("After Tutorial")]
        [SerializeField] private GameObject bossSelectionUI;

        [Header("Quest Transition")]
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField, Min(0f)] private float fadeDuration = 0.5f;
        [SerializeField, Min(0f)] private float fadeHoldDuration = 0.3f;

        private bool isTransitioning;
        private int currentStepIndex;
        private bool isRunning;

        private TutorialDataSO CurrentStep =>
            tutorialSteps != null && currentStepIndex >= 0 && currentStepIndex < tutorialSteps.Length
                ? tutorialSteps[currentStepIndex]
                : null;

        private void Start()
        {
            ResolvePlayer();
            BeginTutorial();
        }

        private void Update()
        {
            if (!isRunning ||
                isTransitioning ||
                CurrentStep == null ||
                tutorialPlayer == null)
            {
                return;
            }

            CheckCurrentStep();
        }

        private void ResolvePlayer()
        {
            if (tutorialPlayer == null)
                return;

            tutorialPlayer.transform.position = spawnPoint.position;
        }

        private void BeginTutorial()
        {
            currentStepIndex = 0;
            isRunning = tutorialSteps != null && tutorialSteps.Length > 0 && tutorialPlayer != null;

            tutorialRoot?.SetActive(isRunning);
            bossSelectionUI?.SetActive(false);

            if (!isRunning)
            {
                Debug.LogError(
                    tutorialPlayer == null
                        ? "TutorialPlayerController가 연결되지 않았습니다."
                        : "TutorialDataSO가 하나도 연결되지 않았습니다.",
                    this);
                return;
            }

            tutorialPlayer.gameObject.SetActive(true);
            tutorialPlayer.SetInputEnabled(true);
            ShowCurrentStep();
        }

        private void ShowCurrentStep()
        {
            TutorialDataSO step = CurrentStep;
            if (step == null)
            {
                FinishTutorial();
                return;
            }

            stepText?.SetText($"{currentStepIndex + 1} / {tutorialSteps.Length}");
            questText?.SetText(step.QuestName);

            bool isArrivalStep = step.Type == TutorialType.GoArrived;
            destinationMarker?.SetActive(isArrivalStep);
            itemWorldObject?.SetActive(!isArrivalStep);

            if (isArrivalStep)
            {
                if (destination != null)
                    destination.position = new Vector3(step.Position.x, step.Position.y, destination.position.z);

                guideText?.SetText("WASD 또는 방향키로 표시된 장소까지 이동하세요.");
            }
            else
            {
                guideText?.SetText("아이템 가까이 이동한 뒤 F키를 눌러 획득하세요.");
            }
        }

        private void CheckCurrentStep()
        {
            TutorialDataSO step = CurrentStep;

            if (step.Type == TutorialType.GoArrived)
            {
                if (destination == null)
                    return;

                float arrivalRadius = Mathf.Max(0.1f, step.Radius);
                if (Vector2.Distance(tutorialPlayer.Position, destination.position) <= arrivalRadius)
                {
                    CompleteCurrentStep();
                }

                return;
            }

            if (step.Type == TutorialType.GetItem &&
                item != null &&
                Keyboard.current != null &&
                Keyboard.current.fKey.wasPressedThisFrame &&
                Vector2.Distance(tutorialPlayer.Position, item.position) <= itemInteractionRadius)
            {
                itemWorldObject?.SetActive(false);
                CompleteCurrentStep();
            }
        }

        private void CompleteCurrentStep()
        {
            if (isTransitioning)
                return;

            StartCoroutine(QuestTransitionRoutine());
        }

        private void FinishTutorial()
        {
            isRunning = false;
            tutorialRoot?.SetActive(false);
            destinationMarker?.SetActive(false);
            itemWorldObject?.SetActive(false);

            if (tutorialPlayer != null)
            {
                tutorialPlayer.SetInputEnabled(false);
                tutorialPlayer.gameObject.SetActive(false);
            }

            bossSelectionUI.gameObject.SetActive(true);
        }

        private IEnumerator QuestTransitionRoutine()
        {
            isTransitioning = true;

            // 이동 즉시 차단
            tutorialPlayer.SetInputEnabled(false);

            if (fadePanel != null)
                fadePanel.blocksRaycasts = true;

            // 화면을 검게 만든다.
            yield return FadeRoutine(1f);

            // 화면이 가려진 상태에서 다음 퀘스트로 변경한다.
            currentStepIndex++;

            if (currentStepIndex >= tutorialSteps.Length)
            {
                FinishTutorial();
            }
            else
            {
                ShowCurrentStep();
            }

            if (fadeHoldDuration > 0f)
                yield return new WaitForSecondsRealtime(fadeHoldDuration);

            // 변경된 화면을 다시 보여준다.
            yield return FadeRoutine(0f);

            if (fadePanel != null)
                fadePanel.blocksRaycasts = false;

            isTransitioning = false;

            // 튜토리얼이 끝난 경우에는 입력을 다시 켜지 않는다.
            if (isRunning)
                tutorialPlayer.SetInputEnabled(true);
        }

        private IEnumerator FadeRoutine(float targetAlpha)
        {
            if (fadePanel == null)
                yield break;

            float startAlpha = fadePanel.alpha;

            if (fadeDuration <= 0f)
            {
                fadePanel.alpha = targetAlpha;
                yield break;
            }

            float elapsedTime = 0f;

            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.unscaledDeltaTime;

                fadePanel.alpha = Mathf.Lerp(
                    startAlpha,
                    targetAlpha,
                    elapsedTime / fadeDuration);

                yield return null;
            }

            fadePanel.alpha = targetAlpha;
        }
    }
}
