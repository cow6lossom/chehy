using Tyu.Scripts.Modules;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using WSH._01.Scripts.BootsLotusBoss;
using WSH._09.SO;

public class BLDontTouch : MonoBehaviour
{
    [SerializeField] private BossAttackFeel attackFeel = new BossAttackFeel();

    [FormerlySerializedAs("_bossStat")]
    [Header("StatSO")]
    [SerializeField] private BLBossStatDataSO blBossStat;
    
    [Header("Time")]
    [SerializeField] private float _noticeTime; // 예고 시간
    [SerializeField] private float _protectTime; // 공격 받을 시간
    [SerializeField] private float _enterTime; // 우물 들어가는 시간
    
    [SerializeField] private float _dealNoticeTime;
    [SerializeField] private float _dealTime;

    [SerializeField] private float _damage;

    [SerializeField] private LayerMask _whatIsPlayer;
    
    void SettingValue()
    {
        _noticeTime = blBossStat.NoticeTime;
        _protectTime = blBossStat.DealTime;
        _damage = blBossStat.Damage;
        _whatIsPlayer = blBossStat.WhatIsPlayer;
    }
    
    public IEnumerator NoticeTime()
    {
        yield return new WaitForSeconds(_noticeTime);
        BootsLotus boss = GetComponentInParent<BootsLotus>();
        LotusBoss lotus = boss.GetComponentInChildren<LotusBoss>();
        yield return boss.GetComponentInChildren<BootsLotusMovement>().DontTouchMove();
        BootsLotusAttack attacks = transform.parent.GetComponent<BootsLotusAttack>();
        attacks.SetWarning(lotus.transform);
        float guardDuration = lotus.PlayGuard();
        Vector2 footprint = Vector2.one * blBossStat.Range;
        attackFeel.Warning(this, lotus.transform.position, footprint, BossAttackFeel.Water, guardDuration);
        yield return new WaitForSeconds(guardDuration);
        attackFeel.Impact(this, lotus.transform.position, footprint, BossAttackFeel.Water);
        Counter(lotus.transform.position);
        lotus.PlayIdle();

        float remainingRecovery = _protectTime - guardDuration;
        attacks.ShowRecovery(lotus.transform, remainingRecovery);
        if (remainingRecovery > 0f)
            yield return new WaitForSeconds(remainingRecovery);
        yield return new WaitForSeconds(_enterTime);
        attacks.SkillWork();
    }

    private void Counter(Vector2 position)
    {
        Physics2D.SyncTransforms();
        Collider2D target = Physics2D.OverlapBox(position, Vector2.one * blBossStat.Range, 0f, _whatIsPlayer);
        Player player = target != null ? target.GetComponentInParent<Player>() : null;
        if (player != null)
            HealthModule.ApplyHit(player, _damage, transform);
    }
    
    public void GetBossStat(BLBossStatDataSO blBossStat)
    {
        this.blBossStat = blBossStat;
        SettingValue();
    }
}
