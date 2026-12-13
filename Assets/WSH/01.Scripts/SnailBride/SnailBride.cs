using System;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBride : MonoBehaviour, IPlayerTransformReceiver
    {
        [SerializeField] private SnailBrideListSO _skillListSO;
        [SerializeField] private Transform _playerTrm;
        
        [SerializeField] private SnailBrideSkill _skills;
        [SerializeField] private SnailBrideMovement _movement;
        [SerializeField] private SnailBrideHealth _health;
        [SerializeField] private SnailBrideAnimation _animation;
        
        [SerializeField] private bool _secondPage;
        [SerializeField] private bool _allDie;
        private bool _initialized;

        public bool IsInRecovery => isActiveAndEnabled && _skills != null && _skills.IsRecovering;
        public bool IsWaitingForPhaseTwo =>
            _initialized && !_secondPage && _isLiveBachelorCount <= 0;

        public event Func<Action, bool> PlayPhaseTwoCutscene;
        
        [Header("Bachelor")]
        

        [SerializeField] private int _isLiveBachelorCount;

        private void Awake()
        {
            _isLiveBachelorCount = GetComponentsInChildren<Bachelor.Bachelor>().Length;

            _skills = GetComponentInChildren<SnailBrideSkill>();
            _movement = GetComponentInChildren<SnailBrideMovement>();
            _health = GetComponentInChildren<SnailBrideHealth>();
            _animation = GetComponent<SnailBrideAnimation>();
            
            _skills.SetValue(_skillListSO);
            _health.GetStat(_skillListSO.MaxHealth);
        }

        public void Initialize(Transform playerTransform)
        {
            if (_initialized || playerTransform == null)
                return;

            _playerTrm = playerTransform;
            _skills.Initialize(playerTransform);
            _movement.Initialize(_skillListSO.Speed);

            foreach (Bachelor.Bachelor bachelor in GetComponentsInChildren<Bachelor.Bachelor>(true))
            {
                bachelor.Initialize(playerTransform);
            }

            _initialized = true;
        }
        
        private void Update()
        {
            if (!_initialized)
                return;

            _movement.SetMoveDir(_playerTrm.position - transform.position);
            
            if (_secondPage)
                return;
            
            if (_isLiveBachelorCount <= 0)
            {
                _skills.AllDie();
                if (_health.HasReachedSecondPhaseThreshold)
                    BeginPhaseTwoTransition();
            }
        }

        private void OnEnable()
        {
            _health.OnDeath += Dead;
        }

        private void OnDisable()
        {
            _health.OnDeath -= Dead;
        }

        public void DieCount()
        {
            _isLiveBachelorCount = Mathf.Max(0, _isLiveBachelorCount - 1);
        }

        private void BeginPhaseTwoTransition()
        {
            _secondPage = true;
            if (PlayPhaseTwoCutscene?.Invoke(() => CompletePhaseTwoTransition(skipTransform: true)) != true)
                CompletePhaseTwoTransition(skipTransform: false);
        }

        private void CompletePhaseTwoTransition(bool skipTransform)
        {
            _health.BeginSecondPhase();
            _skills.SecondPage(skipTransform);
        }

        void Dead()
        {
            _skills.Dead();
        }
    }
}
