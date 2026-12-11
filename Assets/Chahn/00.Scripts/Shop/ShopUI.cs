using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.Shop
{
    public class ShopUI : MonoBehaviour
    {
        [SerializeField] private ShopInteractable shopInteractable;
        [SerializeField] private GameObject shopPanel;
        [SerializeField] private TextMeshProUGUI coinText;
        [SerializeField] private Button closeButton;

        [Header("Shop Artwork")]
        [SerializeField] private AnimationClip shopkeeperInteractionClip;
        [SerializeField, Min(0f)] private float shopFadeDuration = 0.5f;
        [SerializeField] private Sprite tabSprite;
        [SerializeField] private Sprite activeTabSprite;
        
        [Header("UI Scripts")]
        [SerializeField] private ShopBuyUI shopBuyUI;
        [SerializeField] private ShopSellUI shopSellUI;
        [SerializeField] private ShopHealUI shopHealUI;
        [SerializeField] private ShopLevelUpUI shopLevelUpUI;
        
        [Header("Buttons")]
        [SerializeField] private Button buyPanelButton;
        [SerializeField] private Button sellPanelButton;
        [SerializeField] private Button levelUpPanelButton;

        private CurrencyWallet currencyWallet;
        private Canvas shopCanvas;
        private Coroutine shopOpening;
        private SpriteRenderer shopkeeperRenderer;
        private Sprite idleShopkeeperSprite;
        private CanvasGroup shopFade;
        private Input lockedInput;
        private bool shopkeeperUnfolded;
        
        private bool IsOpen => shopPanel.activeSelf;

        private void Awake()
        {
            shopInteractable.OnInteracted += Toggle;
            shopkeeperRenderer = shopInteractable.GetComponent<SpriteRenderer>();
            if (shopkeeperRenderer != null)
                idleShopkeeperSprite = shopkeeperRenderer.sprite;
            shopCanvas = shopPanel.GetComponentInParent<Canvas>(true)?.rootCanvas;
            shopPanel.SetActive(false);
            if (closeButton != null)
                closeButton.onClick.AddListener(Close);
            
            MenuButtonFeedback.AttachToChildren(shopPanel);
            MenuButtonFeedback.Attach(buyPanelButton);
            MenuButtonFeedback.Attach(sellPanelButton);
            MenuButtonFeedback.Attach(levelUpPanelButton);

            buyPanelButton.onClick.AddListener(OpenBuyPanel);
            sellPanelButton.onClick.AddListener(OpenSellPanel);
            levelUpPanelButton.onClick.AddListener(OpenLevelUpPanel);
            
        }

        public void Initialize(CurrencyWallet wallet, PassiveManager passiveManager)
        {
            if (wallet == null || passiveManager == null)
            {
                return;
            }

            if (currencyWallet != null)
                currencyWallet.OnCoinChanged -= UpdateCoinText;

            currencyWallet = wallet;
            currencyWallet.OnCoinChanged += UpdateCoinText;
            UpdateCoinText(currencyWallet.CurrentCoins);

            shopSellUI?.Initialize(passiveManager);
            shopLevelUpUI?.Initialize(passiveManager);
        }

        private void OnDestroy()
        {
            shopInteractable.OnInteracted -= Toggle;
            if (closeButton != null)
                closeButton.onClick.RemoveListener(Close);

            if (currencyWallet != null)
                currencyWallet.OnCoinChanged -= UpdateCoinText;

            buyPanelButton.onClick.RemoveListener(OpenBuyPanel);
            sellPanelButton.onClick.RemoveListener(OpenSellPanel);
            levelUpPanelButton.onClick.RemoveListener(OpenLevelUpPanel);
        }
        

        public void Toggle()
        {
            if (IsOpen)
            {
                Close();
                return;
            }
            
            if (shopOpening != null)
                return;

            lockedInput = GameSession.Instance != null && GameSession.Instance.player != null
                ? GameSession.Instance.player.InputCompo : null;
            if (lockedInput != null)
                lockedInput.SetPanelOpen(this, true);
            shopOpening = StartCoroutine(OpenAfterInteraction());
        }

        private void MainShopPanelEnabled()
        {
            if (shopHealUI == null || shopBuyUI == null || shopSellUI == null)
            {
                Debug.LogWarning("check inspector");
                Close();
                return;
            }
            
            SetActiveTargetPanel(shopBuyUI.gameObject);
            
            shopHealUI.gameObject.SetActive(true);
            FitShopToCanvas();
            shopPanel.SetActive(true);
        }

        public void Close()
        {
            CancelOpening();
            shopPanel.SetActive(false);
            if (lockedInput != null)
                lockedInput.SetPanelOpen(this, false);
            lockedInput = null;
        }

        private void LateUpdate()
        {
            if (IsOpen)
                FitShopToCanvas();
        }

        private void FitShopToCanvas()
        {
            if (shopCanvas == null || shopPanel.transform is not RectTransform panel)
                return;

            Rect canvas = ((RectTransform)shopCanvas.transform).rect;
            Rect design = panel.rect;
            if (design.width <= 0f || design.height <= 0f)
                return;

            float scale = Mathf.Min(canvas.width / design.width, canvas.height / design.height);
            Vector3 fittedScale = Vector3.one * scale;
            if (panel.localScale != fittedScale)
                panel.localScale = fittedScale;
        }

        private IEnumerator OpenAfterInteraction()
        {
            if (!shopkeeperUnfolded && shopkeeperInteractionClip != null && shopkeeperRenderer != null)
            {
                for (float elapsed = 0f; elapsed < shopkeeperInteractionClip.length; elapsed += Time.unscaledDeltaTime)
                {
                    shopkeeperInteractionClip.SampleAnimation(shopInteractable.gameObject, elapsed);
                    yield return null;
                }

                shopkeeperInteractionClip.SampleAnimation(shopInteractable.gameObject, shopkeeperInteractionClip.length);
                shopkeeperUnfolded = true;
            }

            if (shopCanvas != null)
            {
                CreateShopFade();
                yield return FadeShopTo(1f);
                yield return FadeShopTo(0f);
                ClearShopFade();
            }
            else
            {
                yield return null;
            }

            shopOpening = null;
            MainShopPanelEnabled();
        }

        private void CreateShopFade()
        {
            GameObject overlay = new("Shop Fade", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasGroup), typeof(GraphicRaycaster), typeof(Image));
            RectTransform rect = (RectTransform)overlay.transform;
            rect.SetParent(shopCanvas.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Canvas canvas = overlay.GetComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingOrder = short.MaxValue;
            overlay.GetComponent<Image>().color = Color.black;
            shopFade = overlay.GetComponent<CanvasGroup>();
            shopFade.alpha = 0f;
        }

        private IEnumerator FadeShopTo(float targetAlpha)
        {
            float startAlpha = shopFade.alpha;
            for (float elapsed = 0f; elapsed < shopFadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                shopFade.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / shopFadeDuration);
                yield return null;
            }
            shopFade.alpha = targetAlpha;
        }

        public void ResetShop()
        {
            Close();
            shopkeeperUnfolded = false;
            RestoreShopkeeperSprite();
        }

        private void RestoreShopkeeperSprite()
        {
            if (shopkeeperRenderer != null)
                shopkeeperRenderer.sprite = idleShopkeeperSprite;
        }

        private void ClearShopFade()
        {
            if (shopFade == null)
                return;

            shopFade.gameObject.SetActive(false);
            Destroy(shopFade.gameObject);
            shopFade = null;
        }

        private void CancelOpening()
        {
            if (shopOpening != null)
            {
                StopCoroutine(shopOpening);
                shopOpening = null;
                if (!shopkeeperUnfolded)
                    RestoreShopkeeperSprite();
            }
            ClearShopFade();
        }

        private void OnDisable() => Close();

        private void SetActiveTargetPanel(GameObject targetPanel)
        {
            shopBuyUI.gameObject.SetActive(shopBuyUI.gameObject == targetPanel);
            shopSellUI.gameObject.SetActive(shopSellUI.gameObject == targetPanel);
            shopLevelUpUI.gameObject.SetActive(shopLevelUpUI.gameObject == targetPanel);
            SetTabAppearance(buyPanelButton, shopBuyUI.gameObject == targetPanel);
            SetTabAppearance(levelUpPanelButton, shopLevelUpUI.gameObject == targetPanel);
            SetTabAppearance(sellPanelButton, shopSellUI.gameObject == targetPanel);
        }

        private void SetTabAppearance(Button tab, bool active)
        {
            Sprite sprite = active ? activeTabSprite : tabSprite;
            if (sprite != null && tab.image != null)
                tab.image.sprite = sprite;
        }

        private void OpenBuyPanel() => SetActiveTargetPanel(shopBuyUI.gameObject);
        private void OpenSellPanel() => SetActiveTargetPanel(shopSellUI.gameObject);
        private void OpenLevelUpPanel() => SetActiveTargetPanel(shopLevelUpUI.gameObject);

        private void UpdateCoinText(int coins)
        {
            coinText.SetText(coins.ToString());
        }
    }
}
