using UnityEngine;

namespace Chahn._00.Scripts.Inventory
{
    /// <summary>
    /// 현재 전투 씬의 인벤토리 UI를 영속 플레이어와 연결하고,
    /// 전투 중에는 열리지 않도록 관리합니다.
    /// </summary>
    public sealed class InventorySceneConnector : MonoBehaviour
    {
        [SerializeField] private InventoryUI inventoryUI;
        [SerializeField] private Stage stage;

        private PlayerSkill boundPlayerSkill;
        private bool hasStarted;

        private void Start()
        {
            hasStarted = true;
            BindSceneInventory();
        }

        private void OnEnable()
        {
            if (stage != null)
                stage.GameWinHandler += HandleBossDefeated;

            if (hasStarted)
                BindSceneInventory();
        }

        private void OnDisable()
        {
            if (stage != null)
                stage.GameWinHandler -= HandleBossDefeated;

            if (boundPlayerSkill != null)
            {
                boundPlayerSkill.OnSkillChanged -= inventoryUI.SetPouchBackground;
                boundPlayerSkill.ClearInventoryUI(inventoryUI);
            }

            boundPlayerSkill = null;
        }

        private void BindSceneInventory()
        {
            if (inventoryUI == null)
            {
                Debug.LogError("InventoryUI가 연결되지 않았습니다.", this);
                return;
            }

            GameSession session = GameSession.Instance;
            if (session == null || session.player == null || session.PassiveManager == null)
            {
                Debug.LogError("GameSession의 Player 또는 PassiveManager를 가져오지 못했습니다.", this);
                return;
            }

            boundPlayerSkill = session.player.SkillCompo;
            if (boundPlayerSkill == null)
            {
                Debug.LogError("플레이어의 PlayerSkill을 가져오지 못했습니다.", this);
                return;
            }

            inventoryUI.Initialize(session.PassiveManager);
            inventoryUI.SetCombatState(stage == null || !stage.IsCleared);
            inventoryUI.SetPouchBackground(boundPlayerSkill.currentskill);
            boundPlayerSkill.OnSkillChanged += inventoryUI.SetPouchBackground;
            boundPlayerSkill.SetInventoryUI(inventoryUI);
        }

        private void HandleBossDefeated()
        {
            inventoryUI?.SetCombatState(false);
        }
    }
}
