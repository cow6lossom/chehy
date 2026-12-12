using System.Collections;
using Chahn._00.Scripts.BattleFeedback;
using Chahn._00.Scripts.BattleHUD;
using Tyu.Scripts.Modules;
using UnityEngine;

namespace Chahn._00.Scripts.Shop
{
    public sealed class ShopFlowController : MonoBehaviour
    {
        [Header("Shop")]
        [SerializeField] private GameObject shopWorldObject;
        [SerializeField] private ShopInteractable shopInteractable;
        [SerializeField] private ShopUI shopUI;
        [SerializeField] private ShopController shopController;
        [SerializeField] private BossRewardFlowController bossRewards;
        [SerializeField, Min(0f)] private float rewardDelayAfterLanding = 2f;
        

        [Header("Player Interaction")]
        [SerializeField] private Input playerInput;
        [SerializeField] private InteractModule interactModule;

        [SerializeField] private Stage stage;
        private Coroutine shopReveal;
        private Transform playerTarget;
        private Vector3 shopLandingPosition;

        public void Initialize(
            Player player,
            CurrencyWallet currencyWallet,
            PassiveManager passiveManager)
        {
            if (player == null || currencyWallet == null || passiveManager == null)
            {
                return;
            }

            playerInput = player.InputCompo;
            playerTarget = player.transform;
            shopController?.Initialize(player, currencyWallet, passiveManager);
            shopUI?.Initialize(currencyWallet, passiveManager);
        }
        
        private void Awake()
        {
            if (shopWorldObject != null)
                shopLandingPosition = shopWorldObject.transform.position;
            HideShop(false);
            stage.GameWinHandler += HandleBossDefeated;
            stage.OnNextStage += HandleNextRoomEntered;
        }

        private void OnDestroy()
        {
            stage.GameWinHandler -= HandleBossDefeated;
            stage.OnNextStage -= HandleNextRoomEntered;
            ReleaseRevealInput();
        }
        
        
        public void HandleBossDefeated() //보스 사망 연출과 보상 처리가 끝난 순간 hopFlowController.HandleBossDefeated()를 호출
        {
            if (shopWorldObject == null || shopInteractable == null)
            {
                Debug.LogError("상점 월드 오브젝트 또는 ShopInteractable이 연결되지 않았다.", this);
                return;
            }

            if (shopReveal == null && !shopWorldObject.activeSelf)
                shopReveal = StartCoroutine(RevealShop());
        }

        private IEnumerator RevealShop()
        {
            if (playerInput != null)
                playerInput.SetPanelOpen(this, true);
            BattlefieldOutsideDarkness arena = FindAnyObjectByType<BattlefieldOutsideDarkness>();
            if (arena != null && arena.TryGetArenaCenter(out Vector3 center))
            {
                center.z = shopLandingPosition.z;
                shopLandingPosition = center;
            }

            Camera camera = Camera.main;
            BattleHUDController hud = FindAnyObjectByType<BattleHUDController>();
            BossCombatPresentation presentation = camera != null
                ? camera.GetComponent<BossCombatPresentation>() : null;
            if (presentation != null)
                yield return presentation.FrameShopLanding(shopLandingPosition);

            Vector2 dropPoint = new Vector2(Screen.width * 0.5f, Screen.height * 0.9f);
            if (hud != null)
                yield return hud.PlayBossHealthBarDeath(point => dropPoint = point);

            Transform shopTransform = shopWorldObject.transform;
            Vector3 startPosition = shopLandingPosition + Vector3.up * 4f;
            if (camera != null)
            {
                float depth = camera.WorldToScreenPoint(shopLandingPosition).z;
                startPosition = camera.ScreenToWorldPoint(new Vector3(dropPoint.x, dropPoint.y, depth));
                startPosition.z = shopLandingPosition.z;
            }

            shopTransform.position = startPosition;
            shopController?.BeginShopVisit();
            shopWorldObject.SetActive(true);
            Vector3 cameraOffset = camera != null ? camera.transform.position - startPosition : Vector3.zero;
            const float fallDuration = 0.55f;
            for (float elapsed = 0f; elapsed < fallDuration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = elapsed / fallDuration;
                shopTransform.position = Vector3.Lerp(startPosition, shopLandingPosition, progress * progress);
                presentation?.FollowFallingShop(shopTransform.position, cameraOffset, progress * progress);
                yield return null;
            }

            shopTransform.position = shopLandingPosition;
            presentation?.FollowFallingShop(shopLandingPosition, cameraOffset, 1f);
            yield return null;

            float rewardStartTime = Time.unscaledTime + rewardDelayAfterLanding;
            if (presentation != null)
                yield return presentation.ReturnCameraToPlayer(playerTarget);

            float remainingDelay = rewardStartTime - Time.unscaledTime;
            if (remainingDelay > 0f)
                yield return new WaitForSecondsRealtime(remainingDelay);

            shopInteractable.SetAvailable(true);
            shopReveal = null;
            try
            {
                if (bossRewards != null)
                    bossRewards.BeginReward();
                else
                    Debug.LogError("Boss reward controller is missing.", this);
            }
            finally
            {
                ReleaseRevealInput();
            }
        }
        
        // 다음 방 이동 코드 또는 ShopRoomExitTrigger에서 호출
        public void HandleNextRoomEntered()
        {
            HideShop(true);
        }

        private void ReleaseRevealInput()
        {
            if (playerInput != null)
                playerInput.SetPanelOpen(this, false);
        }

        private void HideShop(bool endVisit)
        {
            if (shopReveal != null)
            {
                StopCoroutine(shopReveal);
                shopReveal = null;
            }
            ReleaseRevealInput();
            shopUI?.Close();

            if (shopInteractable != null)
                shopInteractable.SetAvailable(false);

            if (endVisit)
                shopController?.EndShopVisit();

            if (shopWorldObject != null)
                shopWorldObject.SetActive(false);
        }
    }
}
