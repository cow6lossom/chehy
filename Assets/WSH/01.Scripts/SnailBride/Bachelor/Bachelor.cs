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
        [SerializeField] private float _oneCurrentAttackTime;
        
        [Header("TwoSkill)")]
        [SerializeField] private float _twoAttackCoolTime;
        [SerializeField] private float _twoCurrentAttackTime;

        [SerializeField] private bool _attacking;
        [SerializeField] private bool _isLive;

        private void Awake()
        {
            _health = GetComponentInChildren<BachelorHealth>();
            _movement = GetComponentInChildren<BachelorMovement>();
            
            _normalAttack = GetComponentInChildren<BachelorNormalAttack>();
            _withLive = GetComponentInChildren<BachelorWithLive>();
            
            SetValue();
            _movement.Initialize(3);
        }

        private void OnEnable()
        {
            _isLive = true;
        }

        private void Update()
        {
            if (_attacking && _isLive)
                return;
            
            if (_oneCurrentAttackTime + _oneAttackCoolTime < Time.time)
            {
                StartCoroutine(OneSkill());
            }
            else if (_twoCurrentAttackTime + _twoAttackCoolTime < Time.time)
            {
                StartCoroutine(TwoSkill());
            }
        }

        IEnumerator OneSkill()
        {
            _attacking = true;
            _normalAttack.StartAttack();
            yield return new WaitForSeconds(_normalAttack._readyTime + _normalAttack._recoveryTime);
            _attacking = false;
        }

        IEnumerator TwoSkill()
        {
            _attacking = true;
            _withLive.StartAttack();
            yield return new WaitForSeconds(_withLive._readyTime + _withLive._dealTime);
            _attacking = false;
        }

        void ThreeSkill()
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
        }
    }
}
