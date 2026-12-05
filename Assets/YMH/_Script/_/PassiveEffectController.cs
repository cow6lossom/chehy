using System.Collections.Generic;
using Tyu.Scripts;
using Tyu.Scripts.Results;
using UnityEngine;

[RequireComponent(typeof(PassiveAttackHandler))]
[RequireComponent(typeof(PassiveHealthHandler))]
[RequireComponent(typeof(PassiveDurationHandler))]
public class PassiveEffectController : MonoBehaviour
{
    #region 기본 설정

    [SerializeField] private PassiveManager passiveManager;

    private readonly List<PassiveBase> activePassives = new List<PassiveBase>();

    private PassiveAttackHandler attackHandler;
    private PassiveHealthHandler healthHandler;
    private PassiveDurationHandler durationHandler;

    public IReadOnlyList<PassiveBase> ActivePassives => activePassives;

    public float DamageDealtMultiplier => durationHandler.DamageDealtMultiplier;

    #endregion

    #region 생명주기

    private void Awake()
    {
        attackHandler = GetComponent<PassiveAttackHandler>();
        healthHandler = GetComponent<PassiveHealthHandler>();
        durationHandler = GetComponent<PassiveDurationHandler>();
    }

    private void OnEnable()
    {
        PassiveEvents.OnPassiveEquipped += RegisterPassive;
        PassiveEvents.OnPassiveUnequipped += UnregisterPassive;

        PassiveEvents.OnBasicAttackHit += HandleBasicAttackHit;
        PassiveEvents.OnSkillUsed += HandleSkillUsed;
        PassiveEvents.OnSkillHit += HandleSkillHit;
        PassiveEvents.OnBeingHit += HandleBeingHit;
        PassiveEvents.OnHealthLost += HandleHealthLost;

        SyncEquippedPassives();
    }

    private void OnDisable()
    {
        PassiveEvents.OnPassiveEquipped -= RegisterPassive;
        PassiveEvents.OnPassiveUnequipped -= UnregisterPassive;

        PassiveEvents.OnBasicAttackHit -= HandleBasicAttackHit;
        PassiveEvents.OnSkillUsed -= HandleSkillUsed;
        PassiveEvents.OnSkillHit -= HandleSkillHit;
        PassiveEvents.OnBeingHit -= HandleBeingHit;
        PassiveEvents.OnHealthLost -= HandleHealthLost;
    }

    #endregion

    #region 패시브 등록 및 해제

    private void SyncEquippedPassives()
    {
        if (passiveManager == null)
            return;

        foreach (PassiveBase passive in passiveManager.EquippedPassives)
            RegisterPassive(passive);
    }

    private void RegisterPassive(PassiveBase passive)
    {
        if (passive == null || activePassives.Contains(passive))
            return;

        activePassives.Add(passive);
    }

    private void UnregisterPassive(PassiveBase passive)
    {
        if (passive == null)
            return;

        activePassives.Remove(passive);
    }

    #endregion

    #region 이벤트 전달

    private void HandleBasicAttackHit(IDamageable target)
    {
        attackHandler.HandleBasicAttackHit(activePassives, target);
    }

    private void HandleSkillUsed()
    {
        attackHandler.HandleSkillUsed(activePassives);
    }

    private void HandleSkillHit(IDamageable target)
    {
        attackHandler.HandleSkillHit(activePassives, target);
    }

    private void HandleBeingHit(float damage)
    {
        healthHandler.HandleBeingHit(activePassives, damage);
    }

    private void HandleHealthLost(float amount)
    {
        healthHandler.HandleHealthLost(activePassives, amount, durationHandler);
    }

    #endregion
}
