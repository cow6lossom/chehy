using System.Collections.Generic;
using Chahn._00.Scripts.RewardSystem;
using UnityEngine;

public class RewardUI : MonoBehaviour
{
    [SerializeField]
    private BossRewardFlowController rewardFlowController;

    [SerializeField]
    private PassiveRewardSelectionUI passiveSelectionUI;

    [SerializeField]
    private BossPouchSelectionUI pouchSelectionUI;
    
    [SerializeField]
    private Skill bossRewardSkill;

    public Skill BossRewardSkill
        => bossRewardSkill;

    private Player player;

    private Skill currentSkill;
    

    private void OnEnable()
    {
        rewardFlowController.OnPassiveRewardingStarted
            += OpenPassiveSelection;

        passiveSelectionUI.OnConfirmed
            += HandlePassiveConfirmed;

        pouchSelectionUI.OnConfirmed
            += HandlePouchConfirmed;
    }

    private void OnDisable()
    {
        rewardFlowController.OnPassiveRewardingStarted
            -= OpenPassiveSelection;

        passiveSelectionUI.OnConfirmed
            -= HandlePassiveConfirmed;

        pouchSelectionUI.OnConfirmed
            -= HandlePouchConfirmed;
    }

    private void OpenPassiveSelection(
        IReadOnlyList<PassiveBase> candidates)
    {
        pouchSelectionUI.Close();
        passiveSelectionUI.Open(candidates);
    }

    private void HandlePassiveConfirmed(
        PassiveBase passive)
    {
        if (!rewardFlowController.PassiveSelected(passive))
            return;
        
        player = GameSession.Instance.player;
        currentSkill = player.SkillCompo.currentskill;

        passiveSelectionUI.Close();
        
        pouchSelectionUI.Open(currentSkill, bossRewardSkill);
    }

    private void HandlePouchConfirmed(Skill skill)
    {
        if (!rewardFlowController.PouchSelected(skill))
            return;

        pouchSelectionUI.Close();
    }
    
}
