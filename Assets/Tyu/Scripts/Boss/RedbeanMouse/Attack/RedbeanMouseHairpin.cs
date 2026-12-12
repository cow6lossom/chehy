using System;
using System.Collections.Generic;
using PrimeTween;
using Tyu.Scripts.SO;
using Unity.Cinemachine;
using UnityEngine;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    public class RedbeanMouseHairpin : MonoBehaviour
    {
        [SerializeField] private LineRenderer attackLine;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private Transform returnPos;
        [SerializeField]private BoxCollider2D box;
        [SerializeField] private ContactFilter2D target;
        [SerializeField] private TweenAnimationComponent shootAnim;
        [SerializeField] private TweenAnimationComponent returnAnim;
        [SerializeField] private BoxCollider2D returnAttackRange;
        [SerializeField] private float shootSpeed;
        [SerializeField] private GameObject returnAttackTrm;
        [SerializeField] private Transform startPosition;
        
        private readonly Collider2D[] results = new Collider2D[10];
        private List<IDamageable> attackTarget;
        private bool _isAttacking;
        private AttackSettingSO _atkData;
        private Vector2 _destination;
        private bool _isFollow;
        private Transform _targetPos;
        private Vector2 _endPos;
        private float _targetDistance;
        private float flightDeadline;
        public event Action ReplayAnim;
        private bool _isReturned;
        public bool FlightFinished { get; private set; }
        public void Init(AttackSettingSO data, Transform player)
        {
            gameObject.SetActive(true);
            attackTarget = new List<IDamageable>();
            transform.position = startPosition.position;
            _targetPos = player;
            _atkData = data;
            attackLine.positionCount = 2;
            attackLine.SetPosition(0, startPosition.position);
            _isFollow = true;
            _isAttacking = false;
            _isReturned = false;
            FlightFinished = false;
            rb.linearVelocity = Vector2.zero;
            shootAnim.animation.Trigger();
        }
        private void ConnectLine()
        {
            if (!_isFollow) return;
            attackLine.SetPosition(1, _targetPos.position);
            _endPos = _targetPos.position;
        }
        public void Targeted()
        {
            _isFollow = false;
            ReplayAnim?.Invoke();
        }
        public void Shoot()
        {
            _isAttacking = true;
            attackTarget.Clear();
            var dir = (_endPos - (Vector2)transform.position).normalized;
            _targetDistance = Vector2.Distance(_endPos, transform.position);
            var angle = MathF.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            rb.linearVelocity = dir * shootSpeed;
            flightDeadline = Time.time + 2f * _targetDistance / Mathf.Max(0.01f, Mathf.Abs(shootSpeed)) + 0.25f;
            if (rb.linearVelocity == Vector2.zero)
                FinishFlight();
        }
        private void ShootEnd()
        {
            if (Time.time < flightDeadline && _targetDistance >= Vector2.Distance(_endPos, transform.position))
                return;
            FinishFlight();
        }

        private void FinishFlight()
        {
            FlightFinished = true;
            rb.linearVelocity =  Vector2.zero;
            _isAttacking = false;
            ReplayAnim?.Invoke();
            if(!_isReturned)
                ReturnAnim();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_isAttacking) return;
            if ((target.layerMask.value & (1 << other.gameObject.layer)) == 0) return;
            if (!other.TryGetComponent(out IDamageable hitter)) return;
            if (attackTarget.Contains(hitter)) return;
            attackTarget.Add(hitter);
            Tyu.Scripts.Modules.HealthModule.ApplyHit(hitter, _atkData.Damage, transform); 
        }

        private void ReturnAnim()
        {
            _isReturned = true;
            var dir = (transform.position - returnPos.position).normalized;
            var angle = MathF.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            returnAttackTrm.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            returnAttackTrm.transform.localScale = new Vector3(Vector2.Distance(transform.position, returnPos.position), 
                returnAttackTrm.transform.localScale.y, returnAttackTrm.transform.localScale.z);
            returnAttackTrm.SetActive(true);
            returnAnim.animation.Trigger();
        }

        public void StartReturn()
        {
            var cnt = returnAttackRange.Overlap(target, results);
            if (cnt > 0)
                Attack(cnt);
            ReplayAnim?.Invoke();
            gameObject.transform.position = returnPos.position;
        }
        public void EndReturn() => gameObject.SetActive(false);

        private void Attack(int cnt)
        {
            for (int i = 0; i < cnt; i++)
            {
                if(!results[i].TryGetComponent(out IDamageable hitter)) continue;
                Tyu.Scripts.Modules.HealthModule.ApplyHit(hitter, _atkData.Damage, transform);
            }
        }
        
        

        private void Update()
        {
             if(_isFollow)
                 ConnectLine();
             if(_isAttacking)
                 ShootEnd();
        }
    }
}
