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
    private Input lockedInput;

    private Skill currentSkill;
    

    private void OnEnable()
    {
        passiveSelectionUI.OnConfirmed
            += HandlePassiveConfirmed;

        pouchSelectionUI.OnConfirmed
            += HandlePouchConfirmed;
    }

    private void OnDisable()
    {
        passiveSelectionUI.OnConfirmed
            -= HandlePassiveConfirmed;

        pouchSelectionUI.OnConfirmed
            -= HandlePouchConfirmed;

        ReleasePlayerInput();
    }

    public void Open(IReadOnlyList<PassiveBase> candidates)
    {
        Player rewardPlayer = GameSession.Instance != null ? GameSession.Instance.player : null;
        lockedInput = rewardPlayer != null ? rewardPlayer.InputCompo : null;
        if (lockedInput != null)
            lockedInput.SetPanelOpen(this, true);

        gameObject.SetActive(true);
        if (candidates.Count > 0)
        {
            pouchSelectionUI.Close();
            passiveSelectionUI.Open(candidates);
        }
        else
        {
            OpenPouchSelection();
        }
    }

    private void HandlePassiveConfirmed(
        PassiveBase passive)
    {
        if (!rewardFlowController.PassiveSelected(passive))
            return;
        
        OpenPouchSelection();
    }

    private void OpenPouchSelection()
    {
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
        gameObject.SetActive(false);
    }

    private void ReleasePlayerInput()
    {
        if (lockedInput != null)
            lockedInput.SetPanelOpen(this, false);
        lockedInput = null;
    }
    
}
