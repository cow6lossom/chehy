using System;
using System.Diagnostics;
using Tyu.Scripts;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorMovement : BossMoveModule
    {
        [SerializeField] private Transform _playerTrm;
        
        public void Initialize(float speed)
        {
            Speed = speed;
            StartMove();
        }

        private void Update()
        {
            SetMoveDir(_playerTrm.position - transform.position);
        }

        public void Rush(Vector2 dir, float speed)
        {
            RbCompo.linearVelocity = dir * speed;
        }
    }
}
