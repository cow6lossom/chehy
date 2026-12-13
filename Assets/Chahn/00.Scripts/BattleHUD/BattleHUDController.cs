using System.Collections;
using Chahn._00.Scripts.BattleFeedback;
using Tyu.Scripts.Modules;
using Tyu.Scripts.Modules.Item;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Chahn._00.Scripts.BattleHUD
{
    
    public sealed class BattleHUDController : MonoBehaviour
    {
        [SerializeField] private HealthBarUI playerHealthBar;
        [SerializeField] private HealthBarUI bossHealthBar;
        [SerializeField] private HealthModule bossHealthOverride;
        [SerializeField] private AnimationClip bossHealthBarDeathClip;
        [SerializeField] private Sprite[] bossHealthBarDeathFrames;

        [Header("Player Portrait")]
        [SerializeField] private Image playerPortrait;
        [SerializeField] private Sprite normalPortrait;
        [SerializeField] private Sprite hurtPortrait;
        [SerializeField, Range(0f, 1f)] private float lowHealthThreshold = 0.3f;

        [Header("Current Skill Icon")]
        [SerializeField] private Image currentSkillIcon;
        [SerializeField] private Sprite iconFrameSprite;
        private Image currentSkillFrame;
        private Image heldBossItemFrame;
        [SerializeField] private Sprite defaultSkillIcon;
        [SerializeField] private Sprite ginsengSkillIcon;
        [SerializeField] private Sprite redbeanSkillIcon;
        [SerializeField] private Sprite janghwaHongryeonSkillIcon;
        [SerializeField] private Sprite snailBrideSkillIcon;

        [Header("Held Boss Item")]
        [FormerlySerializedAs("heldItemIcon")]
        [SerializeField] private Image heldBossItemIcon;
        [SerializeField] private Sprite marinatedItemIcon;
        [SerializeField] private Sprite knotItemIcon;
        [SerializeField] private Sprite ssambapItemIcon;

        [Header("Player Damage Feedback")]
        [SerializeField] private Sprite damageFrameSprite;
        [SerializeField, Range(0f, 1f)] private float peakDamageAlpha = 0.8f;
        [SerializeField, Min(0.01f)] private float damageFadeDuration = 0.35f;
        [SerializeField, Min(0f)] private float cameraShakeDuration = 0.18f;
        [SerializeField, Min(0f)] private float cameraShakeStrength = 0.16f;

        private Player boundPlayer;
        private CanvasGroup damageFrame;
        private Coroutine damageFadeRoutine;
        private Coroutine cameraShakeRoutine;
        private Transform shakenCamera;
        private Vector3 cameraOriginalLocalPosition;
        private bool showHitPortrait;
        private ItemHandler boundItemHandler;
        private BossCombatPresentation combatPresentation;
        private Canvas introHiddenCanvas;
        private CanvasGroup hudGroup;
        private bool hiddenForCutscene;
        private bool revealRequested;
        private HealthModule boundBossHealth;

        // 튜토리얼에서 HUD 부분(0 상태·체력, 1 기술·아이템, 2 보스 체력)을 하나씩 강조한다. -1이면 모두 보인다.
        public void ShowTutorialFocus(int section)
        {
            if (playerPortrait != null)
                playerPortrait.sprite = normalPortrait;
            UpdateCurrentSkillIcon(Skill.A1);
            if (heldBossItemIcon != null)
            {
                heldBossItemIcon.sprite = marinatedItemIcon;
                heldBossItemIcon.enabled = marinatedItemIcon != null;
                heldBossItemIcon.gameObject.SetActive(marinatedItemIcon != null);
                IconFrame.Update(heldBossItemIcon, iconFrameSprite, ref heldBossItemFrame);
            }

            SetTutorialHighlight(playerPortrait, section, 0);
            SetTutorialHighlight(playerHealthBar, section, 0);
            SetTutorialHighlight(currentSkillIcon, section, 1);
            SetTutorialHighlight(heldBossItemIcon, section, 1);
            SetTutorialHighlight(bossHealthBar, section, 2);
        }

        // 튜토리얼 안내 상자 바로 아래(gap은 1080 기준 px)로 보스 체력 바를 옮긴다.
        public void PlaceBossBarBelow(RectTransform anchor, float gap)
        {
            if (bossHealthBar == null || anchor == null)
                return;

            Canvas.ForceUpdateCanvases();
            var corners = new Vector3[4];
            anchor.GetWorldCorners(corners);
            float anchorBottom = corners[0].y;
            var bar = (RectTransform)bossHealthBar.transform;
            bar.GetWorldCorners(corners);
            float barTop = corners[1].y;
            bar.position += Vector3.up * (anchorBottom - gap * Screen.height / 1080f - barTop);
        }

        public void EndTutorialPreview()
        {
            UpdateHeldBossItemIcon(null);
            if (bossHealthBar != null)
                bossHealthBar.gameObject.SetActive(false);
        }

        private static void SetTutorialHighlight(Component target, int section, int targetSection)
        {
            if (target == null)
                return;

            if (!target.TryGetComponent(out CanvasGroup group))
                group = target.gameObject.AddComponent<CanvasGroup>();
            group.alpha = section == -1 || section == targetSection ? 1f : 0f;
            group.blocksRaycasts = false;
            target.transform.localScale = Vector3.one * (section == targetSection ? 1.25f : 1f);
        }

        private Vector2 GetBossHealthBarDropPoint()
        {
            if (bossHealthBar == null || bossHealthBar.transform is not RectTransform bar)
                return new Vector2(Screen.width * 0.5f, Screen.height * 0.9f);

            Canvas canvas = GetComponent<Canvas>();
            Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera : null;
            return RectTransformUtility.WorldToScreenPoint(uiCamera, bar.TransformPoint(bar.rect.center));
        }

        public float BeginBossDefeatDrain() => bossHealthBar != null ? bossHealthBar.BeginDefeatDrain() : 0f;

        public void SetBossDefeatFill(float amount) => bossHealthBar?.SetDefeatFill(amount);

        public IEnumerator PlayBossHealthBarDeath(System.Action<Vector2> captureDropPoint)
        {
            if (bossHealthBar != null)
            {
                bossHealthBar.ClearFillForDeath();
                if (bossHealthBarDeathClip != null && bossHealthBarDeathFrames is { Length: > 0 }
                    && bossHealthBar.TryGetComponent(out Image background))
                {
                    float frameRate = bossHealthBarDeathClip.frameRate;
                    int lastFrame = bossHealthBarDeathFrames.Length - 1;
                    for (float elapsed = 0f; elapsed < bossHealthBarDeathClip.length; elapsed += Time.unscaledDeltaTime)
                    {
                        int frame = Mathf.Min(Mathf.FloorToInt(elapsed * frameRate), lastFrame);
                        Sprite sprite = bossHealthBarDeathFrames[frame];
                        if (sprite != null)
                            background.sprite = sprite;

                        yield return null;
                    }
                }
            }

            captureDropPoint?.Invoke(GetBossHealthBarDropPoint());
            gameObject.SetActive(false);
        }

        private void Awake()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null ||
                !mainCamera.TryGetComponent(out combatPresentation) ||
                combatPresentation.IsBattleIntroComplete ||
                !TryGetComponent(out Canvas canvas) || !canvas.enabled)
                return;

            introHiddenCanvas = canvas;
            introHiddenCanvas.enabled = false;
        }

        private IEnumerator Start()
        {
           
            yield return null;

            while (boundPlayer == null)
            {
                boundPlayer = GameSession.Instance != null ? GameSession.Instance.player : FindAnyObjectByType<Player>();

                if (boundPlayer == null)
                    yield return null;
            }

            CreateDamageFrame();
            boundPlayer.OnDamaged += HandlePlayerDamaged;
            boundPlayer.OnHpChanged += UpdatePlayerPortrait;
            UpdatePlayerPortrait(boundPlayer._currentHp);
            playerHealthBar?.Bind(boundPlayer);

            if (boundPlayer.SkillCompo != null)
            {
                boundPlayer.SkillCompo.OnSkillChanged += UpdateCurrentSkillIcon;
                UpdateCurrentSkillIcon(boundPlayer.SkillCompo.currentskill);
            }

            boundItemHandler = boundPlayer.GetComponentInChildren<ItemHandler>(true);
            if (boundItemHandler != null)
            {
                boundItemHandler.OnItemChanged += UpdateHeldBossItemIcon;
                UpdateHeldBossItemIcon(boundItemHandler.CurrentItem);
            }
            else
            {
                UpdateHeldBossItemIcon(null);
            }

          
            if (bossHealthOverride != null)
            {
                while (bossHealthOverride != null && bossHealthOverride.MaxHp <= 0f)
                    yield return null;

                bossHealthBar?.Bind(bossHealthOverride);
                BindBossReveal(bossHealthOverride);
                yield break;
            }

            AbstractBoss boss = null;
            while (boss == null)
            {
                boss = FindAnyObjectByType<AbstractBoss>();

                if (boss == null)
                    yield return null;
            }

            while (boss.healthMd == null || boss.healthMd.MaxHp <= 0f)
                yield return null;

            bossHealthBar?.Bind(boss.healthMd);
            BindBossReveal(boss.healthMd);
        }

        // 인트로 중이라도 플레이어나 보스가 맞으면 HUD를 바로 드러낸다.
        private void BindBossReveal(HealthModule bossHealth)
        {
            boundBossHealth = bossHealth;
            boundBossHealth.OnDamaged += RequestReveal;
        }

        private void RequestReveal() => revealRequested = true;

        private void HandlePlayerDamaged()
        {
            revealRequested = true;
            showHitPortrait = true;
            UpdatePlayerPortrait(boundPlayer._currentHp);

            if (damageFadeRoutine != null)
                StopCoroutine(damageFadeRoutine);

            damageFadeRoutine = StartCoroutine(FadeDamageFrame());

            if (cameraShakeRoutine != null)
            {
                StopCoroutine(cameraShakeRoutine);
                RestoreCameraPosition();
            }

            cameraShakeRoutine = StartCoroutine(ShakeCamera());
        }

        private void UpdatePlayerPortrait(float currentHp)
        {
            if (playerPortrait == null || normalPortrait == null || hurtPortrait == null)
                return;

            float maxHp = boundPlayer.MaxHp;
            bool lowHealth = maxHp > 0f && currentHp <= maxHp * lowHealthThreshold;
            playerPortrait.sprite = showHitPortrait || lowHealth ? hurtPortrait : normalPortrait;
        }

        private void LateUpdate()
        {
            if (introHiddenCanvas != null &&
                (combatPresentation == null || combatPresentation.IsBattleHudReady || revealRequested))
            {
                introHiddenCanvas.enabled = true;
                introHiddenCanvas = null;
                playerHealthBar?.PlayOpening();
                bossHealthBar?.PlayOpening();
            }

            // 컷씬 동안에는 HUD가 컷씬 말풍선·연출 위에 겹치지 않게 숨긴다.
            bool inCutscene = combatPresentation != null && combatPresentation.IsExternalCameraControlled;
            if (inCutscene != hiddenForCutscene)
            {
                hiddenForCutscene = inCutscene;
                if (hudGroup == null && !TryGetComponent(out hudGroup))
                    hudGroup = gameObject.AddComponent<CanvasGroup>();
                hudGroup.alpha = inCutscene ? 0f : 1f;
            }

        }

        private void UpdateCurrentSkillIcon(Skill skill)
        {
            if (currentSkillIcon == null)
                return;

            currentSkillIcon.sprite = skill switch
            {
                Skill.A1 => defaultSkillIcon,
                Skill.A2 => redbeanSkillIcon,
                Skill.A3 => janghwaHongryeonSkillIcon,
                Skill.A4 => snailBrideSkillIcon,
                Skill.A5 => ginsengSkillIcon,
                _ => defaultSkillIcon
            };

            currentSkillIcon.preserveAspect = true;
            currentSkillIcon.enabled = currentSkillIcon.sprite != null;
            IconFrame.Update(currentSkillIcon, iconFrameSprite, ref currentSkillFrame);
        }

        private void UpdateHeldBossItemIcon(AbstractItem item)
        {
            if (heldBossItemIcon == null)
                return;

            Sprite icon = item switch
            {
                MarinatedItem => marinatedItemIcon,
                KnotItem => knotItemIcon,
                SsambapItem => ssambapItemIcon,
                _ => null
            };

            heldBossItemIcon.sprite = icon;
            heldBossItemIcon.preserveAspect = true;
            heldBossItemIcon.enabled = icon != null;
            heldBossItemIcon.gameObject.SetActive(icon != null);
            IconFrame.Update(heldBossItemIcon, iconFrameSprite, ref heldBossItemFrame);
        }

        private void CreateDamageFrame()
        {
            if (damageFrame != null)
                return;

            GameObject frameObject = new("PlayerDamageFrame", typeof(RectTransform), typeof(CanvasGroup));
            RectTransform frameRect = (RectTransform)frameObject.transform;
            frameRect.SetParent(transform, false);
            frameRect.anchorMin = Vector2.zero;
            frameRect.anchorMax = Vector2.one;
            frameRect.offsetMin = Vector2.zero;
            frameRect.offsetMax = Vector2.zero;
            frameRect.SetAsFirstSibling();

            damageFrame = frameObject.GetComponent<CanvasGroup>();
            damageFrame.alpha = 0f;
            damageFrame.interactable = false;
            damageFrame.blocksRaycasts = false;

            if (damageFrameSprite != null)
            {
                GameObject imageObject = new("Hit Frame", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                RectTransform imageRect = (RectTransform)imageObject.transform;
                imageRect.SetParent(frameRect, false);
                imageRect.anchorMin = Vector2.zero;
                imageRect.anchorMax = Vector2.one;
                imageRect.offsetMin = Vector2.zero;
                imageRect.offsetMax = Vector2.zero;

                Image image = imageObject.GetComponent<Image>();
                image.sprite = damageFrameSprite;
                image.color = new Color(0.85f, 0.02f, 0.02f, 1f);
                image.raycastTarget = false;
                return;
            }

            const float thickness = 34f;
            CreateBorder("Top", frameRect, new Vector2(0f, 1f), Vector2.one,
                new Vector2(0f, -thickness), Vector2.zero);
            CreateBorder("Bottom", frameRect, Vector2.zero, new Vector2(1f, 0f),
                Vector2.zero, new Vector2(0f, thickness));
            CreateBorder("Left", frameRect, Vector2.zero, new Vector2(0f, 1f),
                Vector2.zero, new Vector2(thickness, 0f));
            CreateBorder("Right", frameRect, new Vector2(1f, 0f), Vector2.one,
                new Vector2(-thickness, 0f), Vector2.zero);
        }

        private static void CreateBorder(
            string objectName,
            RectTransform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            GameObject borderObject = new(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = (RectTransform)borderObject.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;

            Image image = borderObject.GetComponent<Image>();
            image.color = new Color(0.85f, 0.02f, 0.02f, 1f);
            image.raycastTarget = false;
        }

        private IEnumerator FadeDamageFrame()
        {
            CreateDamageFrame();
            damageFrame.alpha = peakDamageAlpha;

            float elapsed = 0f;
            while (elapsed < damageFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                damageFrame.alpha = Mathf.Lerp(peakDamageAlpha, 0f, elapsed / damageFadeDuration);
                yield return null;
            }

            damageFrame.alpha = 0f;
            damageFadeRoutine = null;
            showHitPortrait = false;
            if (boundPlayer != null)
                UpdatePlayerPortrait(boundPlayer._currentHp);
        }

        private IEnumerator ShakeCamera()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null || cameraShakeDuration <= 0f || cameraShakeStrength <= 0f)
                yield break;

            shakenCamera = mainCamera.transform;
            cameraOriginalLocalPosition = shakenCamera.localPosition;
            float elapsed = 0f;

            while (elapsed < cameraShakeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                Vector2 offset = Random.insideUnitCircle * cameraShakeStrength;
                shakenCamera.localPosition = cameraOriginalLocalPosition + new Vector3(offset.x, offset.y, 0f);
                yield return null;
            }

            RestoreCameraPosition();
            cameraShakeRoutine = null;
        }

        private void RestoreCameraPosition()
        {
            if (shakenCamera != null)
                shakenCamera.localPosition = cameraOriginalLocalPosition;

            shakenCamera = null;
        }

        private void OnDestroy()
        {
            if (boundBossHealth != null)
                boundBossHealth.OnDamaged -= RequestReveal;

            if (boundPlayer != null)
            {
                boundPlayer.OnDamaged -= HandlePlayerDamaged;
                boundPlayer.OnHpChanged -= UpdatePlayerPortrait;

                if (boundPlayer.SkillCompo != null)
                    boundPlayer.SkillCompo.OnSkillChanged -= UpdateCurrentSkillIcon;
            }

            if (boundItemHandler != null)
                boundItemHandler.OnItemChanged -= UpdateHeldBossItemIcon;

            RestoreCameraPosition();
        }
    }
}
