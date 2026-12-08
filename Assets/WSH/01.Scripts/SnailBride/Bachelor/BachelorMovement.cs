using System;
using Tyu.Scripts;
using UnityEngine;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorMovement : BossMoveModule
    {
        [SerializeField] private BachelorHealth _health;
        [SerializeField] private Transform _playerTrm;

        private void OnEnable()
        {
            _health = transform.parent.GetComponentInChildren<BachelorHealth>();
            _health.OnDeath += Dead;
        }

        private void OnDisable()
        {
            _health.OnDeath -= Dead;
        }

        public void Initialize(Transform playerTransform, float speed)
        {
            _playerTrm = playerTransform;
            Speed = speed;
            StartMove();
        }

        private void Update()
        {
            if (_playerTrm == null)
                return;

            SetMoveDir(_playerTrm.position - transform.position);
        }

        public void Skill(Vector2 dir, float speed)
        {
            RbCompo.linearVelocity = dir * speed;
        }

        void Dead()
        {
            StopMove();
        }
    }
}
