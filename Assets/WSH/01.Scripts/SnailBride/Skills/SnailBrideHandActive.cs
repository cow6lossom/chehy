using System;
using System.Collections;
using PrimeTween;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;
using Random = UnityEngine.Random;

namespace WSH._01.Scripts.SnailBride.Skills
{
    public class SnailBrideHandActive : MonoBehaviour
    {
        [SerializeField] private Transform _playerTrm;
        [SerializeField] private Bachelor.Bachelor _bachelor;
        
        [SerializeField] private float _damage;
        [SerializeField] private float _range;
        
        public float readyTime { get; private set; }
        public float recoveryTime { get; private set; }
        public bool IsRecovering => Time.time < recoveryEndsAt;
        private float recoveryEndsAt;

        [SerializeField] private int randValue = 0;

        [SerializeField] private LayerMask _whatIsPlayer;

        public void SetPlayer(Transform playerTransform)
        {
            _playerTrm = playerTransform;
        }

        public void GetBachelor(Bachelor.Bachelor target)
        {
            _bachelor = target;
            recoveryEndsAt = 0f;
        }

        public void SelectAttack()
        {
            randValue = Random.Range(0, 2);

            StartCoroutine(Attack());
        }

        IEnumerator Attack()
        {
            Tween.Position(_bachelor.transform, _playerTrm.position, 3f);
            
            yield return new WaitForSeconds(readyTime);
            if (randValue == 0)
            {
                XAttack();
            }
            else if (randValue == 1)
            {
                YAttack();
            }
            yield return new WaitForSeconds(readyTime);
            if (randValue == 0)
            {
                YAttack();
            }
            else if (randValue == 1)
            {
                XAttack();
            }
            recoveryEndsAt = Time.time + recoveryTime;
        }
        

        void XAttack() // x축 공격
        {
            Debug.Log("x");
            Collider2D target = Physics2D.OverlapBox( _bachelor.transform.position, new Vector2(_range, 3.5f), 0, _whatIsPlayer);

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
            Collider2D target = Physics2D.OverlapBox(_bachelor.transform.position, new Vector2(3.5f, _range), 0, _whatIsPlayer);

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
            readyTime = stat.ReadyTime;
            recoveryTime = stat.RecoveryTime;
        }
    }
}
