using System;
using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;
using Random = UnityEngine.Random;

namespace WSH._01.Scripts.SnailBride.Skills
{
    public class SnailBrideHandActive :  MonoBehaviour
    {
        [SerializeField] private Transform _playerTrm;
        
        [SerializeField] private float _damage;
        [SerializeField] private float _range;
        
        public float _readyTime { get; private set; }
        public float _recoverlyTime { get; private set; }

        [SerializeField] private int randValue = 0;

        [SerializeField] private LayerMask _whatIsPlayer;

        private void Awake()
        {
            _playerTrm = GameObject.FindWithTag("Player").transform;
        }

        public void SelectAttack()
        {
            randValue = Random.Range(0, 2);

            StartCoroutine(Attack());
        }

        IEnumerator Attack()
        {
            yield return new WaitForSeconds(_readyTime);
            if (randValue == 0)
            {
                XAttack();
            }
            else if (randValue == 1)
            {
                YAttack();
            }
            yield return new WaitForSeconds(_readyTime);
            if (randValue == 0)
            {
                YAttack();
            }
            else if (randValue == 1)
            {
                XAttack();
            }
            yield return new WaitForSeconds(_recoverlyTime);
        }
        

        void XAttack() // x축 공격
        {
            Debug.Log("x");
            Collider2D target = Physics2D.OverlapBox(transform.position, new Vector2(_range, 3.5f), 0, _whatIsPlayer);

            if (target != null)
            {
                if (target.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    health.GetDamage(_damage);
                }
            }
        }

        void YAttack() // y축 공격
        {
            Debug.Log("y");
            Collider2D target = Physics2D.OverlapBox(transform.position, new Vector2(3.5f, _range), 0, _whatIsPlayer);

            if (target != null)
            {
                if (target.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    health.GetDamage(_damage);
                }
            }
        }

        public void GetStat(SnailBrideStatSO stat)
        {
            _damage = stat.Damage;
            _range = stat.Range;
            _readyTime = stat.ReadyTime;
            _recoverlyTime = stat.RecoveryTime;
        }
    }
}
