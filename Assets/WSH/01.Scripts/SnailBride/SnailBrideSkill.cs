using System;
using System.Collections;
using System.Text;
using Unity.VisualScripting;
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
        [SerializeField] private SnailBrideAnimation _animation;

        [Header("Animation")]
        [SerializeField, Min(0f)] private float _phaseTransitionDuration = 0.7f;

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
        [SerializeField] private bool _allDie;
        private bool _initialized;

        public bool IsRecovering => _initialized && _isLive &&
            (_secondPage ? _roll.IsRecovering && !rotationInProgress : _handActive.IsRecovering);

        private bool rotationInProgress;

        private void Awake()
        {
            CacheComponents();

            _isLive = true;
        }

        private void CacheComponents()
        {
            _handActive = GetComponentInChildren<SnailBrideHandActive>();
            _roll = GetComponentInChildren<SnailBrideRoll>();
            _rotation = GetComponentInChildren<SnailBrideRotation>();
            _animation = GetComponentInParent<SnailBrideAnimation>();
        }

        private void Start()
        {
            _animation.Idle();
        }

        private void Update()
        {
            if (!_initialized || !_isLive || _attacking)
                return;
            
            if (!_secondPage)
            {
                if (_oneCurrentAttackTime > 0 && !_attacking)
                {
                    _oneCurrentAttackTime -= Time.deltaTime;
                }
                else if (!_attacking)
                {
                    StartCoroutine(OneSkill());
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
            
            if(_threeCurrentAttackTime > 0 && !_attacking)
            {
                _threeCurrentAttackTime -= Time.deltaTime;
            }
            else if (_threeCurrentAttackTime <= 0)
            {
                StartCoroutine(ThreeSkill());
            }
        }

        IEnumerator OneSkill()
        {
            if (_allDie || _bachelorTarget.childCount == 0)
                yield break;

            int count = _bachelorTarget.childCount;
            int start = Random.Range(0, count);
            _bachelor = null;
            for (int offset = 0; offset < count; offset++)
            {
                Transform child = _bachelorTarget.GetChild((start + offset) % count);
                if (child.TryGetComponent(out Bachelor.Bachelor candidate) && candidate.IsAlive)
                {
                    _bachelor = candidate;
                    break;
                }
            }

            if (_bachelor == null)
                yield break;

            _attacking = true;
            _animation.OneSkill();
            _handActive.GetBachelor(_bachelor);
            _bachelor.ThreeSkill();
            _oneCurrentAttackTime = _oneAttackCoolTime;
            yield return new WaitForSeconds(_handActive.readyTime * 2 + _handActive.recoveryTime);
            _animation.Idle();
            _attacking = false;
        }

        IEnumerator TwoSkill() // 구르기
        {
            _attacking = true;
            _animation.TwoSkill();
            _roll.Attack();
            _twoCurrentAttackTime = _twoAttackCoolTime;
            yield return new WaitForSeconds(_roll.readyTime * 3 + _roll.recoveryTime + 5);
            _animation.FiveSkill();
            _attacking = false;
        }
        
        IEnumerator ThreeSkill() // 회전
        {
            _animation.ThreeSkill();
            _rotation.StartAttack();
            rotationInProgress = true;
            _attacking = true;
            _threeCurrentAttackTime = _threeAttackCoolTime;
            yield return new WaitForSeconds(_rotation.readyTime + _rotation.SpinDuration + _rotation.recoveryTime);
            rotationInProgress = false;
            _animation.FiveSkill();
            _attacking = false;
        }

        private IEnumerator SecondPageTransition()
        {
            _secondPage = true;
            _attacking = true;

            _animation.SetSecondPhase(true);
            _animation.FourSkill();

            yield return new WaitForSeconds(_phaseTransitionDuration);

            _animation.FiveSkill();
            _attacking = false;
        }

        public void Dead()
        {
            _isLive = false;
            _attacking = false;

            StopAllCoroutines();
            _roll.Dead();
        }

        public void SecondPage(bool skipTransform = false)
        {
            if (_secondPage)
                return;

            if (skipTransform)
            {
                _secondPage = true;
                _attacking = false;
                _animation.EnterSecondPhaseIdle();
                return;
            }

            StartCoroutine(SecondPageTransition());
        }

        public void AllDie()
        {
            _allDie = true;
        }
        
        public void SetValue(SnailBrideListSO stat)
        {
            // 부모 SnailBride의 Awake가 먼저 실행될 수 있으므로
            // 자식 컴포넌트의 Awake 실행 순서에 의존하지 않고 참조를 보장한다.
            CacheComponents();

            _handActive.GetStat(stat.SnailBrideList[0]);
            _roll.GetStat(stat.SnailBrideList[1]);
            _rotation.GetStat(stat.SnailBrideList[2]);

            _oneAttackCoolTime = stat.SnailBrideList[0].CoolTime;
            _twoAttackCoolTime  = stat.SnailBrideList[1].CoolTime;
            _threeAttackCoolTime = stat.SnailBrideList[2].CoolTime;

            _oneCurrentAttackTime = _oneAttackCoolTime;
            _twoCurrentAttackTime = _twoAttackCoolTime;
            _threeCurrentAttackTime = _threeAttackCoolTime;
        }

        public void Initialize(Transform playerTransform)
        {
            if (_initialized || playerTransform == null)
                return;

            CacheComponents();
            _handActive.SetPlayer(playerTransform);
            _roll.SetPlayer(playerTransform);
            _rotation.SetPlayer(playerTransform);
            _initialized = true;
        }
    }
}
