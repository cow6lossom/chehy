using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._09.SO;

namespace WSH._01.Scripts.BootsLotusBoss
{
    public class BLWaterPillar : MonoBehaviour
    {
        [SerializeField] private BossAttackFeel attackFeel = new BossAttackFeel();

        [Header("StatSO")]
        [SerializeField] private BLBossStatDataSO blBossStat;
        
        [SerializeField] private Transform _boots;
        [SerializeField] private Transform _lotus;
        [SerializeField] private Transform _centerTrm; // 공격 범위 중심
        [SerializeField] private Vector2 _range; // 범위
        
        [Header("Stat")]
        [SerializeField] private float _damage; // 공격력

        [Header("Time")]
        [SerializeField] private float _noticeTime; // 예고 시간
        [SerializeField] private float _dealTime; // 공격 받을 시간
        [SerializeField] private float _enterTime; // 우물 들어가는 시간
    
        [SerializeField] private LayerMask _whatIsPlayer;
        
        private LotusBoss lotusVisual;
        private GameObject waterPath;

        private void Awake()
        {
            lotusVisual = _lotus.GetComponent<LotusBoss>();
        }

        void SettingValue()
        {
            _range = new Vector2(blBossStat.Range, 1.5f);
            
            _damage = blBossStat.Damage;
            _noticeTime = blBossStat.NoticeTime;
            _dealTime = blBossStat.DealTime;
            _enterTime = blBossStat.EnterTime;

            _whatIsPlayer = blBossStat.WhatIsPlayer;
        }

        void Attack()
        {
            transform.parent.GetComponent<BootsLotusAttack>().ShowRecovery(_lotus, _dealTime);
            Collider2D[] target = Physics2D.OverlapBoxAll(_centerTrm.position, _range, _whatIsPlayer);

            foreach (var player in target)
            {
                if (player.TryGetComponent<HealthModule>(out var health))
                {
                    HealthModule.ApplyHit(health, _damage, _lotus);
                }
            }
            StartCoroutine(DealTime());
        }
        
        public IEnumerator NoticeTime()
        {
            Debug.Log(1);
            BootsLotusMovement movement = transform.root.GetComponentInChildren<BootsLotusMovement>();
            movement.BossExit(_boots, new Vector3(-8, -5, 0));
            movement.BossExit(_lotus, new Vector3(8, -5, 0));
            transform.parent.GetComponent<BootsLotusAttack>().SetWarning(_lotus);
            const float stompWindup = 0.2f;
            float windup = Mathf.Min(stompWindup, _noticeTime);
            waterPath = lotusVisual.PlayEffect(LotusBoss.WaterPath, "Lotus Water Path",
                _centerTrm.position, new Color(0.65f, 1f, 0.62f, 0.9f), -5,
                _noticeTime + movement.AppearanceCameraLeadTime, _range.x);

            yield return new WaitForSeconds(_noticeTime - windup + movement.AppearanceCameraLeadTime);
            lotusVisual.PlayStomp();
            attackFeel.Warning(this, _centerTrm.position, _range, BossAttackFeel.Water, windup);
            yield return new WaitForSeconds(windup);

            if (waterPath != null)
                Destroy(waterPath);
            int columns = Mathf.Max(1, Mathf.CeilToInt(_range.x / 2.4f));
            for (int i = 0; i < columns; i++)
            {
                float x = ((i + 0.5f) / columns - 0.5f) * _range.x;
                lotusVisual.PlayEffect(LotusBoss.WaterPillar, "Lotus Water Pillar",
                    _centerTrm.position + Vector3.right * x, new Color(0.40f, 1f, 0.45f), 1,
                    width: _range.x / columns);
            }
            attackFeel.Impact(this, _centerTrm.position, _range, BossAttackFeel.Water);
            Attack();
        }

        IEnumerator DealTime()
        {
            yield return new WaitForSeconds(_dealTime);

            yield return new WaitForSeconds(_enterTime);
            transform.root.GetComponentInChildren<BootsLotusMovement>().BossEnter(_boots);
            transform.root.GetComponentInChildren<BootsLotusMovement>().BossEnter(_lotus);
            StartCoroutine(transform.parent.GetComponent<BootsLotusAttack>().NextSkill());
        }

        public void GetBossStat(BLBossStatDataSO blBossStat)
        {
            this.blBossStat = blBossStat;
            SettingValue();
        }

        public void Dead()
        {
            StopAllCoroutines();
            if (waterPath != null)
                Destroy(waterPath);
        }

        private void OnDrawGizmos()
        {
            if(_centerTrm == null || blBossStat == null) return;
            
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(_centerTrm.position, _range);
        }
    }
}
