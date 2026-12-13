using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.BootsLotusBoss;
using WSH._09.SO;

public class BLGrudge : MonoBehaviour // 장화의 원한
{
    [SerializeField] private BossAttackFeel attackFeel = new BossAttackFeel();

    [Header("StatSO")] private BLBossStatDataSO _blBossStat;

    [SerializeField] private BossAnimation _animation;
    [SerializeField] private Transform _myself;
    private Transform _playerTrm;

    [Header("Stat")]
    [SerializeField] private float _damage; // 공격력

    [Header("Time")]
    [SerializeField] private float _noticeTime; // 예고 시간
    [SerializeField] private float _dealTime; // 공격 받을 시간
    [SerializeField] private float _enterTime; // 우물 들어가는 시간
    [SerializeField] private float _lastPotectTime;
    [SerializeField] private float _coolPotectTime;

    [Header("Range")]
    [SerializeField] private float _angleRange; // 각도 범위 - 개별
    [SerializeField] private float _radiusRange; // 각도 길이 - 개별
    [SerializeField] private float _segments; // 범위 분할 개수 - 개별

    [SerializeField] private bool _attacking; // 공격 상태
    [SerializeField] private bool _targeting;

    [SerializeField] private LayerMask _whatIsPlayer;
    
    private Vector2 _attackDirection = Vector2.right;

    public void SetPlayer(Transform player)
    {
        _playerTrm = player;
    }

    private void OnEnable()
    {
        _animation.OnOneSkillAttack += Attack;
    }

    private void OnDisable()
    {
        _animation.OnOneSkillAttack -= Attack;
    }
    
    void SettingValue()
    {
        _damage = _blBossStat.Damage;
        _noticeTime = _blBossStat.NoticeTime;
        _dealTime = _blBossStat.DealTime;
        _enterTime = _blBossStat.EnterTime;
        _radiusRange = _blBossStat.Range;

        _whatIsPlayer = _blBossStat.WhatIsPlayer;
    }

    private void Update()
    {
        if (_targeting)
        {
            _attackDirection = (_playerTrm.position - _myself.position).normalized;
            _radiusRange = GetDistance();
        }
    }

    void Attack()
    { 
        transform.parent.GetComponent<BootsLotusAttack>().ShowRecovery(_myself, _dealTime);
        Vector3 impactPosition = _myself.position + (Vector3)_attackDirection * 0.75f;
        attackFeel.Impact(this, impactPosition, new Vector2(1.9f, 1.1f), BossAttackFeel.Water);
        Collider2D[] target = Physics2D.OverlapCircleAll(_myself.position, _radiusRange, _whatIsPlayer);

        foreach (var player in target)
        {
            Vector2 direction = player.transform.position - _myself.position;
            float angle = Vector2.Angle(_attackDirection, direction); // 방향 구하기

            if (angle <= _angleRange / 2f)
            {
                if (player.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    HealthModule.ApplyHit(health, _damage, _myself);
                }
            }
        }
        StartCoroutine(DealTime());
    }

    public IEnumerator NoticeTime()
    {
        int random = Random.Range(0, 2);
        BootsLotusMovement movement = transform.root.GetComponentInChildren<BootsLotusMovement>();
        movement.BossExit(_myself, new Vector3(random == 0 ? -8 : 8, -5, 0));
        transform.parent.GetComponent<BootsLotusAttack>().SetWarning(_myself);
        
        _targeting = true;
        yield return new WaitForSeconds(_noticeTime - 1 + movement.AppearanceCameraLeadTime);
        Vector3 cuePosition = _myself.position + (Vector3)_attackDirection * 0.55f;
        attackFeel.Warning(this, cuePosition, new Vector2(1.7f, 0.9f), BossAttackFeel.Water, 1.4f);
        _targeting = false;
        yield return new WaitForSeconds(1.4f);
        _animation.OneSkill();
    }

    IEnumerator DealTime()
    {
        yield return new WaitForSeconds(_dealTime);
        yield return new WaitForSeconds(_enterTime);

        if (_lastPotectTime + _coolPotectTime < Time.time)
        {
            yield return new WaitForSeconds(_enterTime);
            _lastPotectTime = Time.time;
            StartCoroutine(transform.parent.GetComponent<BootsLotusAttack>().dontTouch.NoticeTime());
        }
        else
        {
            StartCoroutine(transform.parent.GetComponent<BootsLotusAttack>().NextSkill());
            transform.root.GetComponentInChildren<BootsLotusMovement>().BossEnter(_myself);
        }

        _targeting = false;
    }

    public void GetBossStat(BLBossStatDataSO blBossStat)
    {
        _blBossStat = blBossStat;
        SettingValue();
    }

    public void Dead()
    {
        StopCoroutine(NoticeTime());
        StopCoroutine(DealTime());
    }
    
    private void OnDrawGizmos()
    {
        if (_blBossStat == null) return;
        
        Gizmos.color = Color.red;

        Vector3 center = _myself.position;
        Vector3 previousPoint = center;
        
        // 캐릭터가 바라보는 방향
        float forwardAngle = Mathf.Atan2(_attackDirection.y, _attackDirection.x) * Mathf.Rad2Deg; // 플레이어가 바라보는 방향

        float startAngle = forwardAngle - _angleRange / 2f; // 부채꼴이 시작하는 각도

        for (int i = 0; i <= _segments; i++)
        {
            float currentAngle = startAngle + (_angleRange / _segments) * i; // 현재 각도를 초기 각도와 i만큼 더함

            float radian = currentAngle * Mathf.Deg2Rad; // 현재 각도를 라디안으로 변환

            Vector3 direction = new Vector3(Mathf.Cos(radian), Mathf.Sin(radian), 0f); // 방향 설정

            Vector3 currentPoint = center + direction * _radiusRange; // 중앙 + 반지름(+방향)

            Gizmos.DrawLine(center, currentPoint); // 중앙에 그리기

            if (i > 0)
                Gizmos.DrawLine(previousPoint, currentPoint); // 채우기

            previousPoint = currentPoint; // 이전 점 좌표를 현재 좌표로 채우기
        }
    }

    float GetDistance()
    {
        return Vector2.Distance(_myself.position, _playerTrm.position);
    }
}
