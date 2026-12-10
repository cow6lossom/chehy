using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class BossRewardFlowController : MonoBehaviour
{

    [SerializeField] private Stage stage;
    [SerializeField] private ShopConfig shopConfig;

    [SerializeField, Min(1)]
    private int passiveCandidateCount = 3;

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
        // 고정 보상은 패시브 후보 생성 가능 여부와 관계없이 먼저 지급한다.
        if (GameSession.Instance == null ||
            GameSession.Instance.CurrencyWallet == null)
        {
            Debug.LogError("GameSession 또는 CurrencyWallet이 없습니다.", this);
            return;
        }

        GameSession.Instance.CurrencyWallet.Add(250);

        if (!GeneratePassiveCandidates())
        {
            Debug.LogError("패시브 보상 후보를 생성하지 못했습니다.", this);
            return;
        }
        
        //2.ui관련 스크립트에다가 패시브 선택 ui 띄우라고 요청
        OnPassiveRewardingStarted?.Invoke(passiveCandidates);
        
        isRewarding = true;
        isPouchSelected = false;
        isPassiveSelected = false;
    }

    private bool GeneratePassiveCandidates()
    {
        passiveCandidates.Clear();

        if (shopConfig == null)
        {
            Debug.LogError("보상 후보 생성에 사용할 ShopConfig가 연결되지 않았습니다.", this);
            return false;
        }

        if (GameSession.Instance == null ||
            GameSession.Instance.PassiveManager == null)
        {
            Debug.LogError("GameSession 또는 PassiveManager가 없습니다.", this);
            return false;
        }

        PassiveManager passiveManager = GameSession.Instance.PassiveManager;
        List<PassiveData> availableData = new();

        foreach (PassiveData passiveData in shopConfig.PassivePool)
        {
            if (passiveData == null || availableData.Contains(passiveData))
                continue;

            PassiveBase ownedPassive = FindOwnedPassive(passiveManager, passiveData);

            if (ownedPassive != null && ownedPassive.Level >= 3)
                continue;

            availableData.Add(passiveData);
        }

        int count = Mathf.Min(passiveCandidateCount, availableData.Count);

        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(0, availableData.Count);
            PassiveData selectedData = availableData[randomIndex];
            availableData.RemoveAt(randomIndex);

            PassiveBase candidate = PassiveFactory.Create(selectedData);
            if (candidate == null)
                continue;

            PassiveBase ownedPassive = FindOwnedPassive(passiveManager, selectedData);
            if (ownedPassive != null)
                candidate.Level = Mathf.Min(ownedPassive.Level + 1, 3);

            passiveCandidates.Add(candidate);
        }

        if (passiveCandidates.Count < passiveCandidateCount)
        {
            Debug.LogWarning(
                $"패시브 보상 후보가 부족하여 {passiveCandidates.Count}개만 생성했습니다.",
                this);
        }

        return passiveCandidates.Count > 0;
    }

    private static PassiveBase FindOwnedPassive(
        PassiveManager passiveManager,
        PassiveData passiveData)
    {
        foreach (PassiveBase ownedPassive in passiveManager.OwnedPassives)
        {
            if (ownedPassive != null && ownedPassive.Data == passiveData)
                return ownedPassive;
        }

        return null;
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
