using System.Collections;
using UnityEngine;

namespace WSH._01.Scripts.BootsLotusBoss
{
    public class BootsLotusController : AbstractBoss
    {
        [Header("Boss")]
        [SerializeField] private BootsBoss _bootsBoss;
        [SerializeField] private LotusBoss _lotusBoss;

        [Header("Scripts")]
        [SerializeField] private BootsLotusHealth _health;
        [SerializeField] private BootsLotusAttack _attack;

        [Header("Time")] [SerializeField] private float _attackBeginTime;

        private bool _initialized;
        private Transform _player;
        private Coroutine _attackRoutine;

        void Awake()
        {
            InitializeCompo();
        }

        public override void Initialize(Transform playerTrm)
        {
            if (_initialized || playerTrm == null) return;
            
            InitializeCompo();
            _player = playerTrm;
            _attack.lotusGrudge.SetPlayer(playerTrm);
            _initialized = true;
            TryStartAttack();
        }

        private void OnEnable()
        {
            TryStartAttack();
        }

        private void OnDisable()
        {
            if (_initialized)
                _attack.pondHand.SetPlayer(null);

            if (_attackRoutine == null)
                return;

            StopCoroutine(_attackRoutine);
            _attackRoutine = null;
        }

        private void TryStartAttack()
        {
            if (!_initialized || !isActiveAndEnabled || _attackRoutine != null)
                return;

            _attack.pondHand.SetPlayer(_player);
            _attackRoutine = StartCoroutine(OnAttack());
        }

        void InitializeCompo()
        {
            _bootsBoss = GetComponentInChildren<BootsBoss>();
            _lotusBoss = GetComponentInChildren<LotusBoss>();
            
            _health = GetComponentInChildren<BootsLotusHealth>();
            _attack = GetComponentInChildren<BootsLotusAttack>();
        }

        IEnumerator OnAttack()
        {
            yield return new WaitForSeconds(_attackBeginTime);
            _attackRoutine = null;
            _attack.SkillWork();
        }
    }
}
