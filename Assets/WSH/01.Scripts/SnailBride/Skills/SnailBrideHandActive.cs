using System;
using System.Collections;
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
        private Coroutine attackRoutine;

        [SerializeField] private int randValue = 0;

        [SerializeField] private LayerMask _whatIsPlayer;

        public void SetPlayer(Transform playerTransform)
        {
            _playerTrm = playerTransform;
        }

        public void GetBachelor(Bachelor.Bachelor target)
        {
            CancelAttack(_bachelor);
            _bachelor = target;
            recoveryEndsAt = 0f;
        }

        public bool SelectAttack(Bachelor.Bachelor attacker)
        {
            if (attacker == null || attacker != _bachelor || !attacker.IsAlive ||
                _playerTrm == null || attackRoutine != null)
                return false;

            randValue = Random.Range(0, 2);

            attackRoutine = StartCoroutine(Attack(attacker));
            return true;
        }

        IEnumerator Attack(Bachelor.Bachelor attacker)
        {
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
            yield return new WaitForSeconds(recoveryTime);
            attackRoutine = null;
            attacker.FinishHandSignal();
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

        public void CancelAttack(Bachelor.Bachelor attacker)
        {
            if (attacker != _bachelor)
                return;

            if (attackRoutine != null)
                StopCoroutine(attackRoutine);

            bool interrupted = attackRoutine != null;
            attackRoutine = null;
            _bachelor = null;
            if (interrupted && attacker != null)
                attacker.FinishHandSignal();
            recoveryEndsAt = 0f;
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
