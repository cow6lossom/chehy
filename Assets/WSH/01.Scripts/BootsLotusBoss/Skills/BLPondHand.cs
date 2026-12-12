using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._09.SO;
using WSH._01.Scripts.BootsLotusBoss;

public class BLPondHand : MonoBehaviour
{
    [SerializeField] private BossAttackFeel attackFeel = new BossAttackFeel();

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
    public bool IsWarning { get; private set; }

    private void Awake()
    {
        lotusVisual = GetComponentInParent<BootsLotus>().GetComponentInChildren<LotusBoss>();
    }
    
    public void SetPlayer(Transform player)
    {
        _player = player;
        if (player != null)
            _lastPassiveTime = Time.time;
        else
            CancelPassiveAttack();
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
                HealthModule.ApplyHit(health, _damage, lotusVisual.transform);
            }
        }
    }

    IEnumerator NoticeTime()
    {
        _passiving = true;
        IsWarning = true;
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
            transform.position, Color.white, 2, lifetime: handWindup + 0.6f,
            width: _range * 2f, speed: handImpactTime / handWindup);
        Vector2 footprint = Vector2.one * (_range * 2f);
        attackFeel.Warning(this, transform.position, footprint, BossAttackFeel.Water, handWindup);
        yield return new WaitForSeconds(handWindup);

        attackFeel.Impact(this, transform.position, footprint, BossAttackFeel.Water);
        IsWarning = false;
        Attack();
        
        _lastPassiveTime = Time.time;
        if (handEffect != null)
            yield return RetractHand();
        _passiving = false;
        _passiveRoutine = null;
    }

    private IEnumerator RetractHand()
    {
        Animator animator = handEffect.GetComponent<Animator>();
        SpriteRenderer renderer = handEffect.GetComponent<SpriteRenderer>();
        float impactPose = 7f / 9f;
        animator.speed = 0f;
        animator.Play(LotusBoss.PondHand, 0, impactPose);
        animator.Update(0f);
        yield return new WaitForSeconds(0.1f);

        const float retractDuration = 0.25f;
        for (float elapsed = 0f; elapsed < retractDuration && handEffect != null; elapsed += Time.deltaTime)
        {
            float progress = Mathf.Clamp01(elapsed / retractDuration);
            animator.Play(LotusBoss.PondHand, 0, impactPose * (1f - progress));
            animator.Update(0f);
            renderer.color = new Color(1f, 1f, 1f, 1f - Mathf.InverseLerp(0.65f, 1f, progress));
            yield return null;
        }

        if (handEffect != null)
            Destroy(handEffect);
        handEffect = null;
        warningEffect = lotusVisual.PlayEffect(LotusBoss.PondWarning, "Lotus Pond Ripple",
            transform.position, new Color(0.75f, 0.9f, 1f, 0.35f), -4, 0.12f, _range * 2f);
    }

    public void GetBossStat(BLBossStatDataSO blBossStat)
    {
        this.blBossStat = blBossStat;
        SettingValue();
    }

    public void Dead()
    {
        defeated = true;
        CancelPassiveAttack();
    }

    private void CancelPassiveAttack()
    {
        IsWarning = false;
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
