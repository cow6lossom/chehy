using System;
using System.Collections;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class Bachelor : MonoBehaviour
    {
        [SerializeField] private SnailBrideListSO _list;
        
        [Header("Compo")]
        [SerializeField] private BachelorHealth _health;
        [SerializeField] private BachelorMovement _movement;
        [Header("Skills")]
        [SerializeField] private BachelorNormalAttack _normalAttack;
        [SerializeField] private BachelorWithLive _withLive;

        [Header("OneSkill")]
        [SerializeField] private float _oneAttackCoolTime;
        [SerializeField] private float _oneLastAttackTime;
        
        [Header("TwoSkill)")]
        [SerializeField] private float _twoAttackCoolTime;
        [SerializeField] private float _twoLastAttackTime;

        [SerializeField] private bool _attacking;

        private void Update()
        {
            if (_attacking)
                return;
            
            if (_oneLastAttackTime + _oneAttackCoolTime < Time.time)
            {
                _attacking = true;
                OneSkill();
            }
            else if (_twoLastAttackTime + _twoAttackCoolTime < Time.time)
            {
                _attacking = true;
                TwoSkill();
            }
        }

        IEnumerator OneSkill()
        {
            _oneLastAttackTime = Time.time;
            _normalAttack.StartAttack();
            yield return new WaitForSeconds(1);
        }

        IEnumerator TwoSkill()
        {
            _twoLastAttackTime = Time.time;
            _withLive.StartAttack();
            yield return new WaitForSeconds(1);
        }

        public void AllCoroutineCancel()
        {
            _normalAttack.StopLogic();
            _withLive.StopAttack();
        }

        void SetValue()
        {
            //_normalAttack.GetStat();
        }
    }
}
