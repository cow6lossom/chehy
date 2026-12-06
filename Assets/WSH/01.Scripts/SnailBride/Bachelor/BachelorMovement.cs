using System;
using Tyu.Scripts;
using UnityEngine;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorMovement : BossMoveModule
    {
        [SerializeField] private BachelorHealth _health;
        [SerializeField] private Transform _playerTrm;

        private void Start()
        {
            _playerTrm = GameObject.FindWithTag("Player").transform;
        }

        private void OnEnable()
        {
            _health = transform.parent.GetComponentInChildren<BachelorHealth>();
            _health.OnDeath += Dead;
        }

        private void OnDisable()
        {
            _health.OnDeath -= Dead;
        }

        public void Initialize(float speed)
        {
            Speed = speed;
            StartMove();
        }

        private void Update()
        {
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
