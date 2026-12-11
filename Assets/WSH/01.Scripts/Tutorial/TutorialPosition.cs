using System;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialPosition : TutorialQuest
    {
        [SerializeField] private Transform _pos;
        
        [SerializeField] private float _range;

        public override void Awake()
        {
            base.Awake();
            
            if(0 < transform.childCount)
                _pos = transform.GetChild(0).transform;
        }

        public override void Mission()
        {
            base.Mission();

            if (_pos == null)
                return;
            
            Collider2D target = Physics2D.OverlapBox(_pos.position, new Vector2 (_range, _range), WhatIsPlayer);

            if (target != null)
            {
                CompleteQuest();
            }
        }

        private void OnDrawGizmos()
        {
            if (_pos == null)
                return;
            
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(_pos.position, new Vector2(_range, _range));
        }
    }
}
