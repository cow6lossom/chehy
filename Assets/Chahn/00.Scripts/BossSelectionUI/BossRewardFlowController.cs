using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class BossRewardFlowController : MonoBehaviour
{

    [SerializeField] private Stage stage;
    [SerializeField] private ShopConfig shopConfig;

    [SerializeField, Min(1)]
    private int passiveCandidateCount = 3;

    [SerializeField] private RewardUI rewardUI;
    private readonly List<PassiveBase> passiveCandidates = new List<PassiveBase>();

    private void OnEnable()
    {
        if (stage != null)
            stage.BossDefeated += BeginReward;
    }

    private void OnDisable()
    {
        if (stage != null)
            stage.BossDefeated -= BeginReward;
    }

    private void BeginReward()
    {
        Player player = GameSession.Instance.player;
        Skill reward = stage.CurrentBoss.RewardSkill;
        player.SkillCompo.UnlockSkill(reward);
        GameSession.Instance.CurrencyWallet.Add(250);
        GeneratePassiveCandidates();
        rewardUI.Open(player, stage.CurrentBoss, passiveCandidates);
    }

    private void GeneratePassiveCandidates()
    {
        passiveCandidates.Clear();

        if (shopConfig == null)
        {
            Debug.LogError("보상 후보 생성에 사용할 ShopConfig가 연결되지 않았습니다.", this);
            return;
        }

        if (GameSession.Instance == null ||
            GameSession.Instance.PassiveManager == null)
        {
            Debug.LogError("GameSession 또는 PassiveManager가 없습니다.", this);
            return;
        }

        PassiveManager passiveManager = GameSession.Instance.PassiveManager;
        List<PassiveData> availableData = new();

        foreach (PassiveData passiveData in shopConfig.PassivePool)
        {
            if (passiveData == null || availableData.Contains(passiveData))
                continue;

            PassiveBase ownedPassive = FindOwnedPassive(passiveManager, passiveData);

            if (ownedPassive == null && !passiveManager.HasFreeSlot)
                continue;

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
    
    public bool TakePassive(PassiveBase passive)
    {
        if (!passiveCandidates.Contains(passive)) return false;
        return GameSession.Instance.PassiveManager.AddPassive(passive);
    }

    public void FinishReward()
    {
        passiveCandidates.Clear();
        stage.FinishReward();
    }
}
