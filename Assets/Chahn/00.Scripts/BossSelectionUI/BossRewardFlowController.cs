using System;
using System.Collections.Generic;
using UnityEngine;

public class BossRewardFlowController : MonoBehaviour
{

    [SerializeField] private Stage stage;

    public event Action<IReadOnlyList<PassiveBase>> OnPassiveRewardingStarted;

    private readonly List<PassiveBase> passiveCandidates = new();
    
    private bool isRewarding;
    private bool isPassiveSelected;
    private bool isPouchSelected;
 

    private void OnEnable()
    {
        if (stage != null)
            stage.GameWinHandler += BeginReward;
    }

    private void OnDisable()
    {
        if (stage != null)
            stage.GameWinHandler -= BeginReward;
    }
    
    private void BeginReward()
    {
        //1. 엽전 지급
        GameSession.Instance.CurrencyWallet.Add(250);
        
        //2.ui관련 스크립트에다가 패시브 선택 ui 띄우라고 요청
        OnPassiveRewardingStarted?.Invoke(passiveCandidates);
        
        isRewarding = true;
        isPouchSelected = false;
        isPassiveSelected = false;
    }
    
    public bool PassiveSelected(PassiveBase selectedPassive)
    {
        if (selectedPassive == null) return false;
        PassiveManager passiveManager = GameSession.Instance.PassiveManager;

        if (passiveManager == null) return false;

        if (!passiveManager.AddPassive(selectedPassive))
            return false;
        
        isPassiveSelected = true;
        return true;
    }

    public bool PouchSelected(Skill selectedSkill)
    {
        Player player = GameSession.Instance.player;
        if (player == null) return false;
        player.SkillCompo.SkillChange(selectedSkill);
        
        
        isPouchSelected = true;
        isRewarding = false;
        
        return true;
    }
    
    //흐름: 보스죽음-> stage.Execute 실행 -> stage.GameWinHandler실행 -> BeginReward실행 ->
    //엽전 지급 -> OnPassiveRewardingStarted실행됨 그럼 구독하고 있는 PassiveSelectionUI가 켜짐 -> Passive선택 ->
    //PassiveSelected 실행됨 -> 선택되고 true면 RewardUI스크립트에서 ui 표시하고 등등함 -> 그럼 이제 PouchSelection UI가 켜짐 ->
    //복주머니 선택함 -> PouchSelected 호출됨 -> if (true) 면 ui관련된거 표시되거나 하고 꺼짐(RewardUI스크립트에서)
   
}
