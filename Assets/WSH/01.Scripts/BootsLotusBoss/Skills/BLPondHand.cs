using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._09.SO;
using WSH._01.Scripts.BootsLotusBoss;

public class BLPondHand : MonoBehaviour
{
    [Header("StatSO")]
    [SerializeField] private BLBossStatDataSO blBossStat;
    
    private Transform _player;
    
    [Header("Stat")]
    [SerializeField] private float _damage; // 공격력

    [Header("Time")]
    [SerializeField] private float _noticeTime; // 예고 시간
    [SerializeField] private float _coolPassiveTime;
    [SerializeField] private float _lastPassiveTime;
    
    [SerializeField] private float _range; // 범위
    
    [SerializeField] private bool _passiving;
    
    [SerializeField] private LayerMask _whatIsPlayer;
    
    private Coroutine _passiveRoutine;
    private LotusBoss lotusVisual;
    private GameObject warningEffect;
    private GameObject handEffect;
    private bool defeated;

    private void Awake()
    {
        lotusVisual = GetComponentInParent<BootsLotus>().GetComponentInChildren<LotusBoss>();
    }
    
    public void SetPlayer(Transform player)
    {
        _player = player;
    }
    
    void SettingValue()
    {
        _damage = blBossStat.Damage;
        _noticeTime = blBossStat.NoticeTime;
        _range  = blBossStat.Range;

        _whatIsPlayer = blBossStat.WhatIsPlayer;
    }

    private void Update()
    {
        if (!defeated && _player != null && _lastPassiveTime + _coolPassiveTime < Time.time && !_passiving)
        {
            _passiveRoutine = StartCoroutine(NoticeTime());
        }
    }

    void Attack()
    {
        if (_player == null) return;
        
        Collider2D target = Physics2D.OverlapCircle(transform.position, _range, _whatIsPlayer);

        if (target != null)
        {
            if (target.TryGetComponent<HealthModule>(out HealthModule health))
            {
                health.GetDamage(_damage);
            }
        }
    }

    IEnumerator NoticeTime()
    {
        _passiving = true;
        transform.position = _player.position;
        const float handImpactTime = 7f / 16f;
        float handWindup = Mathf.Min(handImpactTime, Mathf.Max(0.01f, _noticeTime));
        float warningDuration = _noticeTime - handWindup;
        if (warningDuration > 0f)
        {
            warningEffect = lotusVisual.PlayEffect(LotusBoss.PondWarning, "Lotus Pond Warning",
                transform.position, Color.white, -4, warningDuration, _range * 2f);
            yield return new WaitForSeconds(warningDuration);
            if (warningEffect != null)
                Destroy(warningEffect);
        }

        handEffect = lotusVisual.PlayEffect(LotusBoss.PondHand, "Lotus Pond Hand",
            transform.position, Color.white, 2, width: _range * 2f, speed: handImpactTime / handWindup);
        yield return new WaitForSeconds(handWindup);

        Attack();
        
        _lastPassiveTime = Time.time;
        _passiving = false;
        _passiveRoutine = null;
    }

    public void GetBossStat(BLBossStatDataSO blBossStat)
    {
        this.blBossStat = blBossStat;
        SettingValue();
    }

    public void Dead()
    {
        defeated = true;
        if (_passiveRoutine != null)
            StopCoroutine(_passiveRoutine);
        if (warningEffect != null)
            Destroy(warningEffect);
        if (handEffect != null)
            Destroy(handEffect);
        _passiving = false;
        _passiveRoutine = null;
    }
    
    private void OnDrawGizmos()
    {
        if (_player == null) return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _range);
    }
}
