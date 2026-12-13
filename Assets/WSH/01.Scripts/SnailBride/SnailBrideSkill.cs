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

        [Header("Singing Particles")]
        [SerializeField] private Sprite _singingNote;
        [SerializeField] private Material _singingMaterial;
        private ParticleSystem singingParticles;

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
            PlaySingingNotes(_handActive.readyTime * 2f);
            _handActive.GetBachelor(_bachelor);
            _bachelor.ThreeSkill();
            _oneCurrentAttackTime = _oneAttackCoolTime;
            yield return new WaitForSeconds(_handActive.readyTime * 2 + _handActive.recoveryTime);
            _animation.Idle();
            _attacking = false;
        }

        private void PlaySingingNotes(float duration)
        {
            if (_singingNote == null || _singingMaterial == null || duration <= 0f)
                return;

            if (singingParticles == null)
            {
                GameObject emitter = new GameObject("Snail Bride Singing Notes");
                emitter.SetActive(false);
                emitter.transform.SetParent(_animation.transform, false);
                emitter.transform.position = _animation.transform.position + Vector3.up * 0.9f;
                singingParticles = emitter.AddComponent<ParticleSystem>();

                var main = singingParticles.main;
                main.playOnAwake = false;
                main.loop = false;
                main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.75f);
                main.startSpeed = 0f;
                main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.4f);
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.scalingMode = ParticleSystemScalingMode.Local;
                main.maxParticles = 32;

                var shape = singingParticles.shape;
                shape.enabled = false;
                var velocity = singingParticles.velocityOverLifetime;
                velocity.enabled = true;
                velocity.space = ParticleSystemSimulationSpace.World;
                velocity.x = new ParticleSystem.MinMaxCurve(-0.55f, 0.55f);
                velocity.y = new ParticleSystem.MinMaxCurve(0.8f, 1.25f);
                velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

                var fade = singingParticles.colorOverLifetime;
                fade.enabled = true;
                Gradient gradient = new Gradient();
                gradient.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.55f),
                        new GradientAlphaKey(0f, 1f) });
                fade.color = gradient;

                var sheet = singingParticles.textureSheetAnimation;
                sheet.enabled = true;
                sheet.mode = ParticleSystemAnimationMode.Sprites;
                sheet.AddSprite(_singingNote);

                var renderer = emitter.GetComponent<ParticleSystemRenderer>();
                renderer.sharedMaterial = _singingMaterial;
                var properties = new MaterialPropertyBlock();
                properties.SetTexture("_MainTex", _singingNote.texture);
                renderer.SetPropertyBlock(properties);
                if (_animation.TryGetComponent(out SpriteRenderer bossRenderer))
                {
                    renderer.sortingLayerID = bossRenderer.sortingLayerID;
                    renderer.sortingOrder = bossRenderer.sortingOrder + 5;
                }
                emitter.SetActive(true);
            }

            singingParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var settings = singingParticles.main;
            settings.duration = Mathf.Max(0.05f, duration);
            var emission = singingParticles.emission;
            emission.rateOverTime = 7f;
            singingParticles.Play();
            singingParticles.Emit(2);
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
            if (singingParticles != null)
                singingParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _roll.Dead();
        }

        public void SecondPage(bool skipTransform = false)
        {
            if (_secondPage)
                return;

            if (singingParticles != null)
                singingParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);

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
