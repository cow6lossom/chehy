using System;
using System.Collections;
using UnityEngine;
using WSH._01.Scripts.SnailBride.Skills;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBrideSkill : MonoBehaviour
    {
        [Header("Page 1")]
        [SerializeField] private SnailBrideHandActive _handActive;
        [SerializeField] private SnailBrideRoll _roll;
        [SerializeField] private SnailBrideRotation _rotation;

        [Header("OneSkill")]
        [SerializeField] private float _oneAttackCoolTime;
        [SerializeField] private float _oneCurrentAttackTime;
        
        [Header("TwoSkill)")]
        [SerializeField] private float _twoAttackCoolTime;
        [SerializeField] private float _twoCurrentAttackTime;
        
        [Header("ThreeSkill")]
        [SerializeField] private float _threeAttackCoolTime;
        [SerializeField] private float _threeCurrentAttackTime;

        [SerializeField] private bool _secondPage;
        [SerializeField] private bool _attacking;

        private void Awake()
        {
            _handActive = GetComponentInChildren<SnailBrideHandActive>();
            _roll = GetComponentInChildren<SnailBrideRoll>();
            _rotation = GetComponentInChildren<SnailBrideRotation>();
        }

        private void Update()
        {
            if (!_secondPage)
            {
                if (_oneCurrentAttackTime > 0 && !_attacking)
                {
                    _oneCurrentAttackTime -= Time.deltaTime;
                }
                else if (_oneCurrentAttackTime <= 0)
                {
                    
                }

                if (_oneCurrentAttackTime > 0 && !_attacking)
                {
                    
                }
                else if (_twoCurrentAttackTime <= 0)
                {
                    
                }
                
                if (_oneAttackCoolTime + _oneCurrentAttackTime < Time.time)
                {
                    _oneCurrentAttackTime = Time.time;
                }
                else if (_twoCurrentAttackTime + _twoAttackCoolTime < Time.time)
                {
                    Debug.Log("돌진");
                    StartCoroutine(TwoSkill());
                }
                
                return;
            }

            if (_twoCurrentAttackTime + _twoAttackCoolTime < Time.time)
            {
                StartCoroutine(TwoSkill());
            }
            else if (_threeCurrentAttackTime + _twoAttackCoolTime < Time.time)
            {
                _threeCurrentAttackTime = Time.time;
            }
        }

        IEnumerator TwoSkill()
        {
            _twoCurrentAttackTime = Time.time;
            yield return new WaitForSeconds(_roll.readyTime + _roll.recoverlyTime);
        }
        
        IEnumerator ThreeSkill()
        {
            _threeCurrentAttackTime = Time.time;
            yield return new WaitForSeconds(_rotation.readyTime + _rotation.recoverlyTime);
        }
        
        public void SetValue(SnailBrideListSO stat)
        {
            _handActive.GetStat(stat.SnailBrideList[0]);
            _roll.GetStat(stat.SnailBrideList[1]);
            _rotation.GetStat(stat.SnailBrideList[2]);

            _oneAttackCoolTime = stat.SnailBrideList[0].CoolTime;
            _twoAttackCoolTime  = stat.SnailBrideList[1].CoolTime;
            _threeAttackCoolTime = stat.SnailBrideList[2].CoolTime;
        }
    }
}
