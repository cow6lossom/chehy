using System;
using System.Collections;
using Tyu.Scripts;
using Tyu.Scripts.Modules;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class DummyEnemy : HealthModule
    {
        private Animator _animator;
        private SpriteRenderer _spriteRenderer;
        private BossMoveModule _movement;

        [SerializeField] private Transform _playerTrm; // 플레이어 위치
        [SerializeField] private Transform _attackPos; // 공격 위치

        [SerializeField] private float _speed; // 속도
        [SerializeField] private float _damage; // 공격력
        [SerializeField] private float _range; // 범위

        [SerializeField] private float _attackCoolTime; // 공격 쿨타임
        [SerializeField] private float _lastAttackTime; // 마지막 공격 시간

        [SerializeField] private bool _attacking; // 공격중
        [field:SerializeField] public bool IsLive { get; private set; }

        [SerializeField] private LayerMask _whatIsPlayer;
        
        private void Awake()
        {
            if(_playerTrm == null)
                _playerTrm = GameObject.FindWithTag("Player").transform;
            
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _movement = GetComponentInChildren<BossMoveModule>();

            IsLive = true;
            MaxHp = 500;
            _currentHp = MaxHp;
            _movement.Speed = _speed;
        }

        private void OnEnable()
        {
            OnDamaged += OnColorChange;
            OnDeath += Dead;
            _movement.StartMove();
        }

        private void OnDisable()
        {
            OnDamaged -= OnColorChange;
            OnDeath -= Dead;
        }

        void Dead() // 죽을 때
        {
            StopCoroutine(ColorChange());
            Disappear();
            _movement.StopMove();
            IsLive = false;
        }

        private void Update()
        {
            if (!IsLive) // 죽었을 때
                return;

            _movement.SetMoveDir(SetMoveDir()); // 움직임 방향
            
            if (_attackCoolTime + _lastAttackTime <= Time.time && !_attacking) // 쿨타임 됐을 때, 공격중이 아닐 때
                return;
            
            _attackPos.position = transform.position + (Vector3)SetMoveDir() * 1; // 공격 방향

            Collider2D target = Physics2D.OverlapCircle(_attackPos.position, _range,_whatIsPlayer);

            if (target != null)
            {
                _attacking = true;
                
                if (target.TryGetComponent(out HealthModule health))
                {
                    _movement.StopMove();
                    TryAttack();
                }
            }
        }

        void TryAttack() // 에니메이션 호출
        {
            
        }

        public void Attack() // 에니메이션에서 이벤트로 호출
        {
            Collider2D target =
                Physics2D.OverlapCircle(_attackPos.position, _range, _whatIsPlayer, _whatIsPlayer);

            if (target != null)
            {
                if (target.TryGetComponent(out HealthModule health))
                {
                    health.GetDamage(_damage);
                }
            }
        }

        public void EndAttack() // 에니메이션 이벤트가 끝날 때
        {
            _attacking = false;
            _lastAttackTime = Time.time;
            _movement.StartMove();
        }

        Vector2 SetMoveDir()
        {
            return (_playerTrm.position - transform.position).normalized;
        }
        
        void OnColorChange()
        {
            StartCoroutine(ColorChange());
        }

        IEnumerator ColorChange()
        {
            _spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.15f);
            _spriteRenderer.color = Color.white;
        } // 맞았을 때 잠깐 동안 색 전환

        void Disappear()
        {
            //죽는 에니메이션
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_attackPos.position, _range);
        }
    }
}
