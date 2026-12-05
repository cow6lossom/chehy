using System;
using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class Bachelor : MonoBehaviour
    {
        [SerializeField] private SnailBrideListSO _list;
        [SerializeField] private SnailBrideAnimation _animCompo;

        [Header("Compo")]
        [SerializeField] private BachelorHealth _health;
        [SerializeField] private BachelorMovement _movement;
        
        [Header("Skills")]
        [SerializeField] private BachelorNormalAttack _normalAttack;
        [SerializeField] private BachelorWithLive _withLive;

        [Header("TwoSKill")]
        [SerializeField] private float _twoAttackCoolTime;
        [SerializeField] private float _twoCurrentAttackTime;
        
        [SerializeField] private bool _attacking;
        [SerializeField] private bool _isLive;
        
        [SerializeField] private LayerMask _whatIsPlayer;

        private void Awake()
        {
            _health = GetComponentInChildren<BachelorHealth>();
            _movement = GetComponentInChildren<BachelorMovement>();
            
            _normalAttack = GetComponentInChildren<BachelorNormalAttack>();
            _withLive = GetComponentInChildren<BachelorWithLive>();

            _animCompo = transform.parent.parent.GetComponentInChildren<SnailBrideAnimation>();
            
            SetValue();
            _movement.Initialize(2.4f);
        }

        private void OnEnable()
        {
            _isLive = true;
        }

        private void Update()
        {
            if (_attacking && _isLive)
                return;

            Collider2D target = Physics2D.OverlapCircle(transform.position, _normalAttack.range, _whatIsPlayer);
            
            if (target != null)
            {
                if (target.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    StartCoroutine(OneSkill());
                }
            }

            if (_twoCurrentAttackTime > 0)
            {
                _twoCurrentAttackTime -= Time.deltaTime;
            }
            else
            {
                StartCoroutine(TwoSkill());
            }
        }

        IEnumerator OneSkill() // 평타
        {
            _attacking = true;
            _normalAttack.StartAttack();
            yield return new WaitForSeconds(_normalAttack.readyTime + _normalAttack.recoveryTime);
            _attacking = false;
        }

        IEnumerator TwoSkill() // 돌진
        {
            _attacking = true;
            _twoCurrentAttackTime = _twoAttackCoolTime;
            _withLive.StartAttack();
            yield return new WaitForSeconds(_withLive._readyTime + _withLive._dealTime);
            _attacking = false;
        }

        public void ThreeSkill()
        {
            AllCoroutineCancel();
        }
        
        void AllCoroutineCancel()
        {
            _normalAttack.StopLogic();
            _withLive.StopAttack();
        }

        void SetValue()
        { 
            _normalAttack.GetStat(_list.BachelorList[0]);
            _withLive.GetStat(_list.BachelorList[1]);

            _twoAttackCoolTime = _list.BachelorList[1].CoolTime;
        }
    }
}
