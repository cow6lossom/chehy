using System;
using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorWithLive : MonoBehaviour
    {
        [SerializeField] private BachelorMovement _movement;
        
        [SerializeField] private float _damage;
        [SerializeField] private float _range;
        [SerializeField] private float _readyTime;
        [SerializeField] private float _dealTime;

        [SerializeField] private bool _attacking;
        [SerializeField] private bool _attackComplete;

        private void Awake()
        {
            _movement = transform.parent.parent.GetComponentInChildren<BachelorMovement>();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (_attacking && !_attackComplete && other.CompareTag("Player"))
            {
                if (other.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    health.GetDamage(_damage);
                }
                _attackComplete = true;
            }
        }

        public void StartAttack()
        {
            StartCoroutine(AttackLogic());
        }
        
        public void StopAttack()
        {
            StopCoroutine(AttackLogic());
        }

        IEnumerator AttackLogic()
        {
            yield return new WaitForSeconds(_readyTime);
            _attacking = true;
            yield return new WaitForSeconds(_dealTime);
            _attacking = false;
            _attackComplete = false;
        }
    }
}
