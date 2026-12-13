using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Skills
{
    public class SnailBrideRotation : MonoBehaviour
    {
        [SerializeField] private BossAttackFeel attackFeel = new BossAttackFeel();

        [SerializeField] private SnailBrideMovement _movement;
        [SerializeField] private SnailBrideHealth _health;
        
        [SerializeField] private Transform _playerTrm;

        [SerializeField] private Vector2 _moveDir;
        
        [SerializeField] private float _damage;
        [SerializeField] private float _range;
        public float readyTime;
        public float recoveryTime;
        [SerializeField] private float _rollSpeed;
        [SerializeField] private float _attackTime;
        [SerializeField, Min(0f)] private float spinDuration = 4f;
        public float SpinDuration => spinDuration;

        [SerializeField] private bool _attacking;
        [SerializeField] private bool _canAttack;
        
        [SerializeField] private LayerMask _whatIsPlayer;

        private void Awake()
        {
            _movement = transform.parent.parent.GetComponentInChildren<SnailBrideMovement>();
            _health = transform.parent.parent.GetComponentInChildren<SnailBrideHealth>();
        }

        public void SetPlayer(Transform playerTransform)
        {
            _playerTrm = playerTransform;
        }

        private void Update()
        {
            if (!_attacking)
                return;
            
            _playerTrm.position += (transform.position - _playerTrm.position).normalized * (Time.deltaTime * _rollSpeed);

            Collider2D target = Physics2D.OverlapCircle(transform.position, _range, _whatIsPlayer);

            if (target != null && _canAttack)
            {
                if (target.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    HealthModule.ApplyHit(health, _damage, transform);
                    StartCoroutine(WaitAttack());
                }
            }
        }

        public void StartAttack()
        {
            StartCoroutine(RollLogic());
        }

        IEnumerator RollLogic()
        {
            Vector2 footprint = Vector2.one * (_range * 2f);
            attackFeel.Warning(this, transform.position, footprint, BossAttackFeel.Shell, readyTime);
            yield return new WaitForSeconds(readyTime);
            attackFeel.Impact(this, transform.position, footprint, BossAttackFeel.Shell);
            _health.ProtectChange();
            _canAttack = true;
            _attacking = true;
            yield return new WaitForSeconds(spinDuration);
            _health.ProtectChange();
            _attacking = false;
            _canAttack = false;
        }

        IEnumerator WaitAttack()
        {
            _canAttack = false;
            yield return new WaitForSeconds(_attackTime);
            _canAttack = true;
        }

        public void GetStat(SnailBrideStatSO stat)
        {
            _damage = stat.Damage;
            _range = stat.Range;
            readyTime = stat.ReadyTime;
            recoveryTime = stat.RecoveryTime;
        }
    }
}
