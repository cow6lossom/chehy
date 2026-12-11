using System.Collections.Generic;
using Chahn._00.Scripts.RewardSystem;
using UnityEngine;

public class RewardUI : MonoBehaviour
{
    [SerializeField] private BossRewardFlowController rewardFlowController;
    [SerializeField] private PassiveRewardSelectionUI passiveSelectionUI;
    [SerializeField] private BossPouchSelectionUI pouchSelectionUI;

    private Player player;
    private IReadOnlyList<PassiveBase> candidates;
    private float previousTimeScale;

    public void Open(Player owner, BossUIDataSO boss, IReadOnlyList<PassiveBase> passives)
    {
        player = owner;
        candidates = passives;
        Camera camera = Camera.main;
        if (camera != null && camera.TryGetComponent(out Chahn._00.Scripts.BattleFeedback.BossCombatPresentation feedback))
            feedback.EndHitStop();

        previousTimeScale = Time.timeScale;
        player.InputCompo.SetGameplayInput(false);
        Time.timeScale = 0f;
        gameObject.SetActive(true);
        passiveSelectionUI.Close();
        pouchSelectionUI.Open(player.SkillCompo, boss);
    }

    private void OnEnable()
    {
        pouchSelectionUI.OnConfirmed += Equip;
        passiveSelectionUI.OnConfirmed += TakePassive;
    }

    private void Equip(Skill skill)
    {
        player.SkillCompo.CancelSkill();
        player.SkillCompo.SkillChange(skill);
        pouchSelectionUI.Close();

        if (candidates.Count > 0)
            passiveSelectionUI.Open(candidates);
        else
            Finish();
    }

    private void TakePassive(PassiveBase passive)
    {
        if (rewardFlowController.TakePassive(passive))
            Finish();
    }

    private void Finish()
    {
        gameObject.SetActive(false);
        rewardFlowController.FinishReward();
    }

    private void OnDisable()
    {
        pouchSelectionUI.OnConfirmed -= Equip;
        passiveSelectionUI.OnConfirmed -= TakePassive;
        if (player == null) return;

        Time.timeScale = previousTimeScale;
        player.InputCompo.SetGameplayInput(true);
        player = null;
    }
}
