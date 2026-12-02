using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chahn._00.Scripts.Tutorial
{
    public sealed class TutorialSceneController : MonoBehaviour
    {
        [Header("Tutorial Data")]
        [SerializeField] private TutorialDataSO[] tutorialSteps;

        [Header("UI")]
        [SerializeField] private GameObject tutorialRoot;
        [SerializeField] private TMP_Text stepText;
        [SerializeField] private TMP_Text questText;
        [SerializeField] private TMP_Text guideText;
        [SerializeField] private RectTransform playArea;
        [SerializeField] private RectTransform playerIcon;
        [SerializeField] private RectTransform destinationIcon;
        [SerializeField] private RectTransform itemIcon;

        [Header("After Tutorial")]
        [SerializeField] private GameObject bossSelectionRoot;

        [Header("Movement")]
        [SerializeField, Min(1f)] private float moveSpeed = 350f;
        [SerializeField, Min(1f)] private float worldUnitToPixel = 100f;
        [SerializeField, Min(1f)] private float itemInteractionRadius = 100f;
        [SerializeField] private Vector2 itemPosition = new(260f, 0f);

        private int currentStepIndex;
        private bool isRunning;

        private TutorialDataSO CurrentStep =>
            tutorialSteps != null && currentStepIndex >= 0 && currentStepIndex < tutorialSteps.Length
                ? tutorialSteps[currentStepIndex]
                : null;

        private void Start()
        {
            BeginTutorial();
        }

        private void Update()
        {
            if (!isRunning || CurrentStep == null)
                return;

            MovePlayer();
            CheckCurrentStep();
        }

        private void BeginTutorial()
        {
            currentStepIndex = 0;
            isRunning = tutorialSteps != null && tutorialSteps.Length > 0;

            tutorialRoot?.SetActive(isRunning);
            bossSelectionRoot?.SetActive(false);

            if (!isRunning)
            {
                Debug.LogError("TutorialDataSO가 하나도 연결되지 않았습니다.", this);
                return;
            }

            if (playerIcon != null)
                playerIcon.anchoredPosition = new Vector2(-260f, -120f);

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
            destinationIcon?.gameObject.SetActive(isArrivalStep);
            itemIcon?.gameObject.SetActive(!isArrivalStep);

            if (isArrivalStep)
            {
                destinationIcon.anchoredPosition =
                    new Vector2(step.Position.x, step.Position.y) * worldUnitToPixel;
                guideText?.SetText("WASD 또는 방향키로 표시된 장소까지 이동하세요.");
            }
            else
            {
                itemIcon.anchoredPosition = itemPosition;
                guideText?.SetText("아이템 가까이 이동한 뒤 F키를 눌러 획득하세요.");
            }
        }

        private void MovePlayer()
        {
            if (Keyboard.current == null || playerIcon == null || playArea == null)
                return;

            Vector2 direction = Vector2.zero;

            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                direction.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                direction.x += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                direction.y -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                direction.y += 1f;

            Vector2 nextPosition = playerIcon.anchoredPosition
                                   + direction.normalized * (moveSpeed * Time.unscaledDeltaTime);

            Vector2 halfArea = playArea.rect.size * 0.5f;
            Vector2 halfPlayer = playerIcon.rect.size * 0.5f;
            nextPosition.x = Mathf.Clamp(nextPosition.x, -halfArea.x + halfPlayer.x, halfArea.x - halfPlayer.x);
            nextPosition.y = Mathf.Clamp(nextPosition.y, -halfArea.y + halfPlayer.y, halfArea.y - halfPlayer.y);
            playerIcon.anchoredPosition = nextPosition;
        }

        private void CheckCurrentStep()
        {
            TutorialDataSO step = CurrentStep;

            if (step.Type == TutorialType.GoArrived)
            {
                float arrivalRadius = Mathf.Max(1f, step.Radius * worldUnitToPixel);
                if (Vector2.Distance(playerIcon.anchoredPosition, destinationIcon.anchoredPosition) <= arrivalRadius)
                    CompleteCurrentStep();

                return;
            }

            if (step.Type == TutorialType.GetItem &&
                Keyboard.current != null &&
                Keyboard.current.fKey.wasPressedThisFrame &&
                Vector2.Distance(playerIcon.anchoredPosition, itemIcon.anchoredPosition) <= itemInteractionRadius)
            {
                CompleteCurrentStep();
            }
        }

        private void CompleteCurrentStep()
        {
            currentStepIndex++;

            if (currentStepIndex >= tutorialSteps.Length)
            {
                FinishTutorial();
                return;
            }

            ShowCurrentStep();
        }

        private void FinishTutorial()
        {
            isRunning = false;
            tutorialRoot?.SetActive(false);

            if (bossSelectionRoot == null)
            {
                Debug.LogError("보스 선택 UI가 연결되지 않음.", this);
                return;
            }
            
            bossSelectionRoot.SetActive(true);

            BossSelectionUI selectionUI =
                bossSelectionRoot.GetComponentInChildren<BossSelectionUI>(true);

            if (selectionUI == null) return;
            
            Canvas selectionCanvas = selectionUI.GetComponentInParent<Canvas>(true);
            if (selectionCanvas != null)
                selectionCanvas.transform.localScale = Vector3.one;

            selectionUI.gameObject.SetActive(true);
        }
    }
}
