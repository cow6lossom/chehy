using System.Collections;
using System.Linq;
using Chahn._00.Scripts.BattleHUD;
using Chahn._00.Scripts.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace Chahn._00.Scripts.Tutorial
{
    public sealed class TutorialSceneController : MonoBehaviour
    {
        private enum Step
        {
            Move, Attack, Dash, Parry, StatusHud, ItemsHud, BossHud,
            OpenRestArea, ReachRestArea, OpenPouch, EquipPassive, ClosePouch, Lectern
        }

        [SerializeField] private GameObject tutorialRoot;
        [SerializeField] private TMP_Text stepText;
        [SerializeField] private TMP_Text questText;
        [SerializeField] private TMP_Text guideText;
        [SerializeField] private Font guideSourceFont;
        [SerializeField] private TutorialPlayerController tutorialPlayer;
        [SerializeField] private GameObject destinationMarker;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField] private BattleHUDController hudPrefab;
        [SerializeField] private PassiveData[] starterPassives;
        [SerializeField] private Sprite pouchGuideSprite;
        [SerializeField] private Sprite lecternGuideSprite;
        [SerializeField] private Sprite practiceHairpinSprite;
        [SerializeField] private float restAreaBoundary = -2.7f;
        [SerializeField] private float restAreaLeft = 2.5f;
        [SerializeField] private Vector2 lecternSpawnOffset = new(2f, -0.25f);
        [SerializeField] private Camera tutorialCamera;
        [SerializeField] private SpriteRenderer battlefield;
        [SerializeField, Min(0.05f)] private float cameraEaseTime = 0.42f;
        [SerializeField, Min(0.1f)] private float interactionRadius = 1.5f;

        [Header("POP")]
        [Tooltip("어느 단계에서든 튜토리얼을 끝내고 보스 선택으로 넘어가는 버튼")]
        [SerializeField] private Button skipButton;
        [SerializeField] private GameObject bossSelectionUI;
        [Tooltip("튜토리얼 동안 화면을 가리지 않게 꺼 둘 UI(상점·보상). 끝나면 원래 상태로 되돌린다")]
        [SerializeField] private GameObject[] hiddenDuringTutorial;
        [Tooltip("정비 공간 표식 위에서 위아래로 움직이는 화살표. 비우면 chehy의 글자 화살표를 쓴다")]
        [SerializeField] private Sprite destinationArrowSprite;
        [SerializeField] private float destinationArrowHeight = 0.8f;
        [SerializeField] private float destinationArrowAngle = -90f;
        [SerializeField, Min(0.01f)] private float destinationArrowScale = 1f;

        // 튜토리얼을 완료하거나 건너뛴 기록. 진행도 초기화와 따로 PlayerPrefs에 남긴다.
        public const string CompletedTutorialKey = "HasCompletedTutorial";
        // 일시정지 메뉴(30000)보다 아래, 다른 게임 UI보다 위에 안내를 그린다.
        private const int GuideSortingOrder = 29999;

        // 타이틀에서 정한 진입 방식. 씬이 열릴 때 한 번 읽고 지운다.
        private static bool skipTutorialOnLoad;
        private bool skippedTutorial;
        private bool isRunning;
        private bool[] hiddenObjectStates;
        private float restArrowHeight = 0.6f;

        public static void RequestEntry(bool skipTutorial) => skipTutorialOnLoad = skipTutorial;

        public static bool HasCompletedTutorial => PlayerPrefs.GetInt(CompletedTutorialKey, 0) == 1;

        private static void MarkTutorialCompleted()
        {
            PlayerPrefs.SetInt(CompletedTutorialKey, 1);
            PlayerPrefs.Save();
        }

        private const int RequiredAttacks = 3;
        private const float GuideAnchorY = 0.90f;
        private const float BossBarGap = 12f;
        private Step step;
        private CanvasGroup guide;
        private RectTransform guideRect;
        private Vector3 cameraVelocity;
        private float zoomVelocity;
        private Image guideIcon;
        private Transform restArrow;
        private global::lectern bossLectern;
        private BattleHUDController hud;
        private InventoryUI inventory;
        private PassiveManager passives;
        private Vector2 moveStart;
        private int attacks;
        private SpriteRenderer practiceHairpin;
        private Material practiceHairpinMaterial;
        private Vector2 hairpinStart;
        private Vector2 hairpinDirection;
        private float hairpinLaunchedAt;
        private float nextHairpinAt;
        private float lastPracticeClickAt = float.NegativeInfinity;
        private Vector2 lastPracticeClickPosition;
        private bool transitioning;
        private bool waitingForSelection;
        private bool tutorialWorldHidden;
        private bool paused;
        private float previousTimeScale;
        private Rect restArea;
        private TMP_FontAsset runtimeGuideFont;
        private Material runtimeGuideMaterial;

        private void Awake()
        {
            skippedTutorial = skipTutorialOnLoad;
            skipTutorialOnLoad = false;

            // 첫 렌더링 전에 튜토리얼 요소를 끈다.
            if (skippedTutorial)
            {
                HideTutorialElements();
                return;
            }

            SetTutorialOverlaysHidden(true);
            if (skipButton != null)
                skipButton.onClick.AddListener(SkipTutorial);
        }

        private void Start()
        {
            // lectern이 Awake에서 보스 선택 UI를 끄므로, 모든 Awake가 끝난 Start에서 켠다.
            if (skippedTutorial)
            {
                // 보스 선택만 쓰는 진입이므로 독서대도 끈다.
                foreach (GameObject root in gameObject.scene.GetRootGameObjects())
                    if (root.GetComponentInChildren<global::lectern>(true) is { } lecternInScene)
                        lecternInScene.gameObject.SetActive(false);
                bossSelectionUI?.SetActive(true);
                return;
            }

            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            {
                if (bossLectern == null)
                    bossLectern = root.GetComponentInChildren<global::lectern>(true);
                if (inventory == null)
                    inventory = root.GetComponentInChildren<InventoryUI>(true);
            }

            passives = GameSession.Instance != null ? GameSession.Instance.PassiveManager : null;
            if (bossLectern == null || inventory == null || passives == null || hudPrefab == null)
            {
                Debug.LogError("The tutorial requires the lectern, inventory, GameSession and HUD prefab.", this);
                return;
            }

            InventorySceneConnector connector = inventory.GetComponentInParent<InventorySceneConnector>(true);
            if (connector != null)
            {
                connector.enabled = false;
                connector.gameObject.SetActive(true);
            }

            inventory.Initialize(passives);
            inventory.SetCombatState(true);
            inventory.ReserveTutorialGuideSpace();

            restArea = Rect.MinMaxRect(restAreaLeft, -10f, 10f, restAreaBoundary);
            bossLectern.transform.position = spawnPoint.position + (Vector3)lecternSpawnOffset;
            destinationMarker.transform.position = new Vector3(restAreaLeft + 1f, restAreaBoundary - 1f, 0f);
            tutorialPlayer.transform.position = spawnPoint.position;
            moveStart = tutorialPlayer.Position;
            tutorialPlayer.gameObject.SetActive(true);
            GameAudio.Play("BookPageTurn", 0.38f);
            tutorialPlayer.MatchCombatVisual(GameSession.Instance.player);
            tutorialPlayer.SetLockedRestArea(restArea);
            tutorialPlayer.SetInputEnabled(true);

            tutorialRoot.SetActive(true);
            guideRect = (RectTransform)tutorialRoot.transform;
            if (tutorialRoot.GetComponentInParent<Canvas>() is Canvas guideCanvas)
                guideCanvas.sortingOrder = GuideSortingOrder;
            guideRect.pivot = new Vector2(0.5f, 0.5f);
            guideRect.sizeDelta = new Vector2(0f, 112f);
            guide = tutorialRoot.GetComponent<CanvasGroup>();
            if (guide == null)
                guide = tutorialRoot.AddComponent<CanvasGroup>();
            guide.blocksRaycasts = false;
            stepText.gameObject.SetActive(false);
            questText.gameObject.SetActive(false);
            if (guideSourceFont != null)
            {
                runtimeGuideFont = TMP_FontAsset.CreateFontAsset(guideSourceFont, 64, 8,
                    GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
                if (runtimeGuideFont != null)
                    guideText.font = runtimeGuideFont;
            }

            guideText.fontStyle = FontStyles.Normal;
            guideText.outlineWidth = 0f;
            guideText.color = new Color32(51, 29, 23, 255);
            runtimeGuideMaterial = guideText.fontMaterial;
            RectTransform textRect = guideText.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(30f, 12f);
            textRect.offsetMax = new Vector2(-30f, -12f);
            guideText.fontSize = 38f;
            guideText.enableAutoSizing = true;
            guideText.fontSizeMin = 26f;
            guideText.fontSizeMax = 38f;
            guideIcon = new GameObject("Guide Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image))
                .GetComponent<Image>();
            RectTransform iconRect = guideIcon.rectTransform;
            iconRect.SetParent(guideRect, false);
            iconRect.anchorMin = iconRect.anchorMax = new Vector2(0.5f, 1f);
            iconRect.anchoredPosition = new Vector2(0f, 16f);
            iconRect.sizeDelta = new Vector2(48f, 48f);
            guideIcon.preserveAspect = true;
            guideIcon.raycastTarget = false;

            hud = Instantiate(hudPrefab);
            hud.enabled = false;
            if (hud.TryGetComponent(out GraphicRaycaster hudRaycaster))
                hudRaycaster.enabled = false;
            hud.gameObject.SetActive(false);

            restArrow = CreateRestArrow();

            if (fadePanel != null)
            {
                if (fadePanel.TryGetComponent(out Canvas dimCanvas) && hud.TryGetComponent(out Canvas hudCanvas))
                    dimCanvas.sortingOrder = hudCanvas.sortingOrder - 1;
                if (fadePanel.GetComponentInChildren<Image>() is Image dimImage)
                {
                    dimImage.sprite = null;
                    dimImage.type = Image.Type.Simple;
                    dimImage.raycastTarget = false;
                }
                fadePanel.alpha = 0f;
                fadePanel.blocksRaycasts = false;
            }

            FrameCamera(true);
            isRunning = true;
            ShowStep();
        }

        private Transform CreateRestArrow()
        {
            GameObject arrowObject = new("Rest Area Arrow");
            arrowObject.transform.SetParent(destinationMarker.transform, false);
            if (destinationArrowSprite != null)
            {
                SpriteRenderer sprite = arrowObject.AddComponent<SpriteRenderer>();
                sprite.sprite = destinationArrowSprite;
                sprite.sortingOrder = 20;
                arrowObject.transform.localRotation = Quaternion.Euler(0f, 0f, destinationArrowAngle);
                arrowObject.transform.localScale = Vector3.one * destinationArrowScale;
                restArrowHeight = destinationArrowHeight;
            }
            else
            {
                TextMeshPro arrow = arrowObject.AddComponent<TextMeshPro>();
                arrow.font = guideText.font;
                arrow.text = "▼";
                arrow.alignment = TextAlignmentOptions.Center;
                arrow.fontSize = 6f;
                arrow.color = new Color(1f, 0.9f, 0.55f);
                arrow.GetComponent<MeshRenderer>().sortingOrder = 20;
            }

            arrowObject.transform.localPosition = Vector3.up * restArrowHeight;
            return arrowObject.transform;
        }

        private void Update()
        {
            if (restArrow != null && step == Step.ReachRestArea)
                restArrow.localPosition = Vector3.up * (restArrowHeight + Mathf.Sin(Time.unscaledTime * 5f) * 0.12f);

            // 일시정지 메뉴가 열린 동안에는 튜토리얼 입력을 받지 않는다.
            if (!isRunning || guide == null || transitioning || PauseMenuUI.IsPaused)
                return;

            if (waitingForSelection)
            {
                // 보스 선택 화면 위로 튜토리얼 HUD가 겹치지 않게 함께 숨긴다.
                if (bossLectern.IsBossSelectionOpen)
                {
                    SetGuideVisible(false);
                    hud.gameObject.SetActive(false);
                    SetTutorialWorldVisible(false);
                }
                else if (!bossLectern.IsOpeningBossSelection)
                {
                    waitingForSelection = false;
                    SetGuideVisible(true);
                    hud.gameObject.SetActive(true);
                    SetTutorialWorldVisible(true);
                    tutorialPlayer.SetInputEnabled(true);
                }
                return;
            }

            if (step == Step.Parry)
            {
                UpdateParryPractice();
                return;
            }

            bool click = Mouse.current?.leftButton.wasPressedThisFrame == true;
            bool pouchKey = Keyboard.current?.rKey.wasPressedThisFrame == true;
            bool interacted = Keyboard.current?.fKey.wasPressedThisFrame == true;

            switch (step)
            {
                case Step.Move when Vector2.Distance(tutorialPlayer.Position, moveStart) >= 1.5f:
                case Step.StatusHud or Step.ItemsHud or Step.BossHud when click:
                case Step.OpenRestArea when click || Keyboard.current?.anyKey.wasPressedThisFrame == true:
                case Step.ReachRestArea when restArea.Contains(tutorialPlayer.Position):
                case Step.EquipPassive when passives.EquippedPassives.Count > 0:
                    StartCoroutine(AdvanceGuide());
                    break;
                case Step.Attack when click:
                    if (!tutorialPlayer.PlayPracticeAttack(attacks % 2 + 1))
                        break;
                    attacks++;
                    if (attacks >= RequiredAttacks)
                        StartCoroutine(AdvanceGuide());
                    else
                        ShowStep();
                    break;
                case Step.Dash when Mouse.current?.rightButton.wasPressedThisFrame == true:
                    tutorialPlayer.PlayPracticeDash();
                    StartCoroutine(AdvanceGuide());
                    break;

                case Step.OpenPouch when pouchKey:
                case Step.ClosePouch when pouchKey:
                    inventory.ToggleInventory();
                    if (inventory.IsOpen == (step == Step.OpenPouch))
                        StartCoroutine(AdvanceGuide());
                    break;
                case Step.Lectern when interacted &&
                    Vector2.Distance(tutorialPlayer.Position, bossLectern.transform.position) <= interactionRadius:
                    waitingForSelection = true;
                    tutorialPlayer.SetInputEnabled(false);
                    // 독서대에서 보스 선택을 열면 튜토리얼을 끝까지 진행한 것으로 저장한다.
                    MarkTutorialCompleted();
                    SetTutorialOverlaysHidden(false);
                    bossLectern.IsInteraction();
                    break;
            }
        }

        private void UpdateParryPractice()
        {
            const float speed = 4.5f;
            const float travelDistance = 8f;
            float now = Time.unscaledTime;
            Vector2 playerPosition = tutorialPlayer.Position;
            if (practiceHairpin == null)
            {
                if (now < nextHairpinAt)
                    return;

                LaunchPracticeHairpin(playerPosition, now);
            }

            if (Mouse.current?.rightButton.wasPressedThisFrame == true)
            {
                lastPracticeClickAt = now;
                lastPracticeClickPosition = playerPosition;
                tutorialPlayer.PlayPracticeDash();
            }

            float distance = Mathf.Min(travelDistance, (now - hairpinLaunchedAt) * speed);
            Vector2 point = hairpinStart + hairpinDirection * distance;
            practiceHairpin.transform.position = (Vector3)point + Vector3.up * 0.35f;

            float previousDistance = Mathf.Max(0f, distance - Time.unscaledDeltaTime * speed);
            if (now - lastPracticeClickAt <= 0.28f &&
                DistanceToHairpinSweep(lastPracticeClickPosition, previousDistance, distance) <= 0.65f)
            {
                Destroy(practiceHairpin.gameObject);
                practiceHairpin = null;
                guideText.SetText("패링 성공!");
                GameAudio.Impact(true);
                StartCoroutine(AdvanceAfterParry());
                RuntimeSkillVfx.PlayParry(this, (Vector3)point + Vector3.up * 0.35f);
                return;
            }

            bool contacted = DistanceToHairpinSweep(playerPosition, previousDistance, distance) <= 0.28f;
            if (!contacted && distance < travelDistance)
                return;

            Destroy(practiceHairpin.gameObject);
            practiceHairpin = null;
            nextHairpinAt = now + 0.65f;
            if (contacted)
                GameAudio.Play("PlayerHit");
            guideText.SetText(contacted
                ? "비녀가 닿기 직전에 우클릭으로 대시하세요. 곧 다시 날아와요."
                : "비녀가 가까워지면 우클릭으로 대시해서 피하세요. 곧 다시 날아와요.");
        }

        private void LaunchPracticeHairpin(Vector2 target, float now)
        {
            practiceHairpin = new GameObject("Tutorial Practice Hairpin").AddComponent<SpriteRenderer>();
            practiceHairpin.transform.SetParent(transform, false);
            practiceHairpin.sprite = practiceHairpinSprite;
            practiceHairpin.sortingOrder = 12000;
            if (practiceHairpinMaterial == null && Shader.Find("Sprites/Default") is Shader shader && shader != null)
                practiceHairpinMaterial = new Material(shader);
            practiceHairpin.sharedMaterial = practiceHairpinMaterial;
            if (practiceHairpinSprite != null)
            {
                Vector3 size = practiceHairpinSprite.bounds.size;
                practiceHairpin.transform.localScale = Vector3.one * (1f / Mathf.Max(size.x, size.y));
            }

            float side = target.x > 0f ? -1f : 1f;
            hairpinStart = target + Vector2.right * (side * 4.2f);
            hairpinDirection = (target - hairpinStart).normalized;
            practiceHairpin.flipX = side > 0f;
            hairpinLaunchedAt = now;
            lastPracticeClickAt = float.NegativeInfinity;
        }

        private float DistanceToHairpinSweep(Vector2 target, float previousDistance, float distance)
        {
            float along = Mathf.Clamp(Vector2.Dot(target - hairpinStart, hairpinDirection),
                previousDistance, distance);
            return Vector2.Distance(target, hairpinStart + hairpinDirection * along);
        }
        private IEnumerator AdvanceAfterParry()
        {
            transitioning = true;
            yield return new WaitForSecondsRealtime(0.35f);
            yield return AdvanceGuide();
        }

        private void ShowStep()
        {
            destinationMarker.SetActive(step == Step.ReachRestArea);
            bossLectern.gameObject.SetActive(step == Step.Lectern);

            bool explainingHud = step is Step.StatusHud or Step.ItemsHud or Step.BossHud;
            if (fadePanel != null)
                fadePanel.alpha = explainingHud ? 0.82f : 0f;
            guideIcon.sprite = step switch
            {
                Step.OpenPouch or Step.EquipPassive or Step.ClosePouch => pouchGuideSprite,
                Step.Lectern => lecternGuideSprite,
                _ => null
            };
            guideIcon.enabled = guideIcon.sprite != null;

            if (step == Step.StatusHud)
                hud.gameObject.SetActive(true);
            if (explainingHud || step == Step.OpenRestArea)
            {
                hud.ShowTutorialFocus(explainingHud ? (int)step - (int)Step.StatusHud : -1);
                // 보스 체력 바가 안내 상자와 겹치지 않게 상자 바로 아래로 내린다.
                PositionGuide();
                hud.PlaceBossBarBelow(guideRect, BossBarGap);
            }

            switch (step)
            {
                case Step.StatusHud:
                    SetPaused(true);
                    break;
                case Step.ReachRestArea:
                    hud.EndTutorialPreview();
                    tutorialPlayer.SetLockedRestArea(null);
                    SetPaused(false);
                    break;
                case Step.OpenPouch:
                    foreach (PassiveData data in starterPassives)
                    {
                        if (data != null && !passives.OwnedPassives.Any(p => p.Data == data))
                            passives.AddPassive(PassiveFactory.Create(data));
                    }
                    inventory.SetCombatState(false);
                    SetPaused(true);
                    break;
                case Step.Lectern:
                    SetPaused(false);
                    break;
            }

            (string title, string instruction) = step switch
            {
                Step.Move => ("이동", "WASD를 눌러 이동하세요."),
                Step.Attack => ("공격", $"마우스 왼쪽 버튼으로 공격하세요.  {attacks} / {RequiredAttacks}"),
                Step.Dash => ("대시", "마우스 오른쪽 버튼을 눌러 대시하세요."),
                Step.Parry => ("\uD328\uB9C1", "비녀가 닿기 직전에 마우스 오른쪽 버튼을 눌러 대시로 피하세요."),
                Step.StatusHud => ("상태와 체력", "초상화와 체력 바로 내 상태를 확인할 수 있습니다. 클릭하여 계속."),
                Step.ItemsHud => ("아이템", "아이콘에서 현재 기술과 보유 아이템을 확인할 수 있습니다. 클릭하여 계속."),
                Step.BossHud => ("보스 체력", "화면 위쪽에서 보스의 체력을 확인할 수 있습니다. 클릭하여 계속."),
                Step.OpenRestArea => ("정비 공간", "오른쪽 아래 정비 공간에서 패시브를 장착할 수 있습니다. 아무 키나 눌러 계속하세요."),
                Step.ReachRestArea => ("정비 공간", "↓ 아래쪽 표시가 있는 정비 공간으로 이동하세요."),
                Step.OpenPouch => ("복주머니 열기", "R키를 눌러 복주머니를 열 수 있습니다."),
                Step.EquipPassive => ("패시브 장착", "패시브를 클릭하고 ‘선택’ 버튼을 눌러 장착할 수 있습니다."),
                Step.ClosePouch => ("복주머니 닫기", "R키를 다시 눌러 복주머니를 닫을 수 있습니다."),
                _ => ("독서대", "독서대 가까이에서 F를 눌러 보스를 선택하세요.")
            };

            stepText.SetText($"{(int)step + 1} / {(int)Step.Lectern + 1}");
            questText.SetText(title);
            guideText.SetText(instruction);
        }

        private void LateUpdate()
        {
            if (!isRunning || guide == null || waitingForSelection)
                return;

            FrameCamera(false);
            PositionGuide();
        }

        private void FrameCamera(bool immediate)
        {
            if (tutorialCamera == null || battlefield == null)
                return;

            Bounds field = battlefield.bounds;
            float aspect = tutorialCamera.aspect;
            float maxSize = Mathf.Min(field.extents.y, field.extents.x / aspect) - 0.02f;
            Vector2 player = tutorialPlayer.Position;
            Vector2 focus = player + Vector2.up * 0.55f;
            float desiredSize = step switch
            {
                Step.Attack or Step.Parry => 4.2f,
                Step.Lectern => 4.5f,
                Step.Dash or Step.OpenRestArea or Step.ReachRestArea => 5.2f,
                _ => 4.8f
            };

            if (step is Step.OpenRestArea or Step.ReachRestArea or Step.Lectern)
            {
                Vector2 landmark = step == Step.Lectern
                    ? bossLectern.transform.position : destinationMarker.transform.position;
                focus = Vector2.Lerp(player, landmark, 0.5f) + Vector2.up * 0.35f;
                Vector2 separation = landmark - player;
                desiredSize = Mathf.Max(desiredSize,
                    Mathf.Abs(separation.y) * 0.5f + 0.8f,
                    (Mathf.Abs(separation.x) * 0.5f + 0.8f) / aspect);
            }

            float size = immediate ? maxSize : Mathf.Min(maxSize,
                Mathf.SmoothDamp(tutorialCamera.orthographicSize, Mathf.Min(desiredSize, maxSize),
                    ref zoomVelocity, cameraEaseTime, Mathf.Infinity, Time.unscaledDeltaTime));
            tutorialCamera.orthographicSize = size;

            float halfWidth = size * aspect;
            Vector3 current = tutorialCamera.transform.position;
            Vector3 goal = new(
                Mathf.Clamp(focus.x, field.min.x + halfWidth, field.max.x - halfWidth),
                Mathf.Clamp(focus.y, field.min.y + size, field.max.y - size), current.z);
            Vector3 position = immediate ? goal : Vector3.SmoothDamp(current, goal, ref cameraVelocity,
                cameraEaseTime, Mathf.Infinity, Time.unscaledDeltaTime);
            position.x = Mathf.Clamp(position.x, field.min.x + halfWidth, field.max.x - halfWidth);
            position.y = Mathf.Clamp(position.y, field.min.y + size, field.max.y - size);
            tutorialCamera.transform.position = position;
        }

        // 안내 상자는 화면 위쪽 한 자리에 고정한다. 플레이어·목적지 위치에 따라 줄을 옮기면 상자가 갑자기 튄다.
        private void PositionGuide()
        {
            guideRect.anchorMin = new Vector2(0.12f, GuideAnchorY);
            guideRect.anchorMax = new Vector2(0.88f, GuideAnchorY);
            guideRect.anchoredPosition = Vector2.zero;
        }

        private void SetPaused(bool value)
        {
            if (paused == value)
                return;

            if (value)
                previousTimeScale = Time.timeScale;

            paused = value;
            Time.timeScale = value ? 0f : previousTimeScale;
            tutorialPlayer.SetInputEnabled(!value);
        }

        private void OnDisable()
        {
            if (paused)
            {
                Time.timeScale = previousTimeScale;
                paused = false;
            }
        }

        // 어느 단계에서든 진행 중인 연출을 멈추고 보스 선택으로 넘어간다.
        public void SkipTutorial()
        {
            if (!isRunning)
                return;

            StopAllCoroutines();
            transitioning = false;
            SetPaused(false);
            if (inventory != null && inventory.IsOpen)
                inventory.CloseInventory();
            if (practiceHairpin != null)
            {
                Destroy(practiceHairpin.gameObject);
                practiceHairpin = null;
            }
            if (hud != null)
                hud.gameObject.SetActive(false);
            if (fadePanel != null)
            {
                fadePanel.alpha = 0f;
                fadePanel.blocksRaycasts = false;
            }

            MarkTutorialCompleted();
            isRunning = false;
            waitingForSelection = false;
            SetGuideVisible(false);
            destinationMarker.SetActive(false);
            tutorialPlayer.SetInputEnabled(false);
            SetTutorialOverlaysHidden(false);
            bossLectern.gameObject.SetActive(true);
            SetTutorialWorldVisible(false);
            bossSelectionUI?.SetActive(true);
        }

        // 보스 선택 화면에서는 쓰지 않는 튜토리얼 배경·플레이어·독서대를 끈다.
        private void SetTutorialWorldVisible(bool visible)
        {
            if (tutorialWorldHidden == !visible)
                return;

            tutorialWorldHidden = !visible;
            if (battlefield != null && battlefield.transform.parent != null)
                battlefield.transform.parent.gameObject.SetActive(visible);
            tutorialPlayer.gameObject.SetActive(visible);
            if (bossLectern != null)
                bossLectern.gameObject.SetActive(visible);
        }

        private void SetGuideVisible(bool visible)
        {
            tutorialRoot.SetActive(visible);
            if (skipButton != null)
                skipButton.gameObject.SetActive(visible);
        }

        private void SetTutorialOverlaysHidden(bool hidden)
        {
            if (hiddenDuringTutorial == null)
                return;

            if (hidden)
                hiddenObjectStates = new bool[hiddenDuringTutorial.Length];
            else if (hiddenObjectStates == null)
                return;

            for (int i = 0; i < hiddenDuringTutorial.Length; i++)
            {
                GameObject target = hiddenDuringTutorial[i];
                if (target == null)
                    continue;

                if (hidden)
                {
                    hiddenObjectStates[i] = target.activeSelf;
                    target.SetActive(false);
                }
                else
                {
                    target.SetActive(hiddenObjectStates[i]);
                }
            }

            if (!hidden)
                hiddenObjectStates = null;
        }

        private void HideTutorialElements()
        {
            SetGuideVisible(false);
            destinationMarker.SetActive(false);
            SetTutorialWorldVisible(false);
            if (fadePanel != null)
            {
                fadePanel.alpha = 0f;
                fadePanel.blocksRaycasts = false;
            }
        }

        private void OnDestroy()
        {
            if (skipButton != null)
                skipButton.onClick.RemoveListener(SkipTutorial);
            if (practiceHairpinMaterial != null)
                Destroy(practiceHairpinMaterial);
            if (runtimeGuideMaterial != null)
                Destroy(runtimeGuideMaterial);
            if (runtimeGuideFont == null)
                return;

            foreach (Texture2D atlas in runtimeGuideFont.atlasTextures)
                Destroy(atlas);
            Destroy(runtimeGuideFont.material);
            Destroy(runtimeGuideFont);
        }

        private IEnumerator AdvanceGuide()
        {
            transitioning = true;
            GameAudio.Play("TurnThePage", 0.25f);
            yield return FadeGuide(0f);
            step++;
            ShowStep();
            yield return FadeGuide(1f);
            transitioning = false;
        }

        private IEnumerator FadeGuide(float target)
        {
            const float duration = 0.18f;
            float start = guide.alpha;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                guide.alpha = Mathf.Lerp(start, target, elapsed / duration);
                yield return null;
            }
            guide.alpha = target;
        }
    }
}
