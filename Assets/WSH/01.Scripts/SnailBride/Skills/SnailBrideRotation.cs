using System.Collections;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Skills
{
    public class SnailBrideRotation : MonoBehaviour
    {
        [SerializeField] private SnailBrideMovement _movement;
        
        [SerializeField] private Transform _playerTrm;

        [SerializeField] private Vector2 _moveDir;
        
        [SerializeField] private float _damage;
        [SerializeField] private float _range;
        public float readyTime;
        public float recoverlyTime;
        [SerializeField] private float _rollSpeed;

        [SerializeField] private bool _attacking;

        private void Awake()
        {
            _movement = transform.parent.parent.GetComponentInChildren<SnailBrideMovement>();
        }

        private void Update()
        {
            if (!_attacking)
                return;
            
            _playerTrm.position += (transform.position - _playerTrm.position).normalized * (Time.deltaTime * _rollSpeed);
        }

        private void StartAttack()
        {
            StartCoroutine(RollLogic());
        }

        IEnumerator RollLogic()
        {
            yield return new WaitForSeconds(readyTime);
            _attacking = true;
            yield return new WaitForSeconds(recoverlyTime);
            _attacking = false;
        }

        public void GetStat(SnailBrideStatSO stat)
        {
            _damage = stat.Damage;
            _range = stat.Range;
            readyTime = stat.ReadyTime;
            recoverlyTime = stat.RecoveryTime;
        }
    }
}
