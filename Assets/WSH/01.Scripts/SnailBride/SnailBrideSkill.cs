using System;
using System.Collections;
using MoreMountains.FeedbacksForThirdParty;
using UnityEngine;
using WSH._01.Scripts.SnailBride.Skills;
using WSH._01.Scripts.SO;
using Random = UnityEngine.Random;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBrideSkill : MonoBehaviour
    {
        [SerializeField] private Transform _bachelorTarget;
        [SerializeField] private Bachelor.Bachelor _bachelor;
            
        [Header("SkillCompo")] // 그냥 스킬
        [SerializeField] private SnailBrideHandActive _handActive;
        [SerializeField] private SnailBrideRoll _roll;
        [SerializeField] private SnailBrideRotation _rotation;

        [Header("OneSkill")] // 손짓
        [SerializeField] private float _oneAttackCoolTime;
        [SerializeField] private float _oneCurrentAttackTime;
        
        [Header("TwoSkill)")] // 3돌진
        [SerializeField] private float _twoAttackCoolTime;
        [SerializeField] private float _twoCurrentAttackTime;
        
        [Header("ThreeSkill")] // 회전
        [SerializeField] private float _threeAttackCoolTime;
        [SerializeField] private float _threeCurrentAttackTime;

        [SerializeField] private bool _secondPage;
        [SerializeField] private bool _attacking;
        [SerializeField] private bool _isLive;

        private void Awake()
        {
            _handActive = GetComponentInChildren<SnailBrideHandActive>();
            _roll = GetComponentInChildren<SnailBrideRoll>();
            _rotation = GetComponentInChildren<SnailBrideRotation>();
        }

        private void Update()
        {
            if (_attacking && _isLive)
                return;
            
            if (!_secondPage)
            {
                if (_oneCurrentAttackTime > 0 && !_attacking)
                {
                    _oneCurrentAttackTime -= Time.deltaTime;
                }
                else if (!_attacking)
                {
                    OneSkill();
                }
                
                return;
            }

            // 2 페이지 ===
            
            if (_twoCurrentAttackTime > 0 && !_attacking)
            {
                _twoCurrentAttackTime -= Time.deltaTime;
            }
            else if (_twoCurrentAttackTime <= 0)
            {
                StartCoroutine(TwoSkill());
            }
            else if(_threeCurrentAttackTime > 0 && !_attacking)
            {
                _threeCurrentAttackTime -= Time.deltaTime;
            }
            else if (_threeCurrentAttackTime <= 0)
            {
                StartCoroutine(ThreeSkill());
            }
        }

        void OneSkill()
        {
            _attacking = true;
            
            int randValue = Random.Range(0, _bachelorTarget.childCount);

            _bachelor = _bachelorTarget.transform.GetChild(randValue).GetComponent<Bachelor.Bachelor>();
            _bachelor.ThreeSkill();
        }

        IEnumerator TwoSkill() // 구르기
        {
            _attacking = true;
            yield return new WaitForSeconds(_roll.readyTime * 3 + _roll.recoverlyTime);
        }
        
        IEnumerator ThreeSkill() // 회전
        {
            _rotation.StartAttack();
            _attacking = true;
            yield return new WaitForSeconds(_rotation.readyTime + _rotation.recoverlyTime);
            _attacking = false;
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
