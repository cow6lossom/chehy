using System;
using PrimeTween;
using Tyu.Scripts.SO;
using UnityEngine;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public class RedbeanMouseHairpin : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private LineRenderer attackLine;
        [SerializeField] private Rigidbody2D rb;

        [Header("Settings")]
        [SerializeField] private ContactFilter2D target;
        [SerializeField] private TweenSettings<Vector2> ShootingSetting;
        [SerializeField] private float ShootingDistance;
        [SerializeField] private TweenSettings<Vector2> GetSetting;

        private readonly Collider2D[] _overlaps = new Collider2D[10];
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[10];

        private bool _isAttacked;
        private AttackSettingSO _atkData;
        private IDamageable _player;
        private ContactFilter2D _playerFilter;
        private BoxCollider2D _box;
        private SpriteRenderer _sprite;
        private Tween _moveTween;

        public float ShootingRange => ShootingDistance;

        private void Awake()
        {
            _box = GetComponent<BoxCollider2D>();
            _sprite = GetComponent<SpriteRenderer>();
            attackLine.widthCurve = AnimationCurve.Constant(0f, 1f, 1f);
        }

        public void Init(AttackSettingSO data, Transform player)
        {
            _atkData = data;
            _player = player.GetComponentInParent<IDamageable>();
            _playerFilter = target;
            if (_playerFilter.useLayerMask && _player is Component playerComponent)
            {
                int layers = _playerFilter.layerMask;
                foreach (var collider in playerComponent.GetComponentsInChildren<Collider2D>(true))
                    layers |= 1 << collider.gameObject.layer;

                _playerFilter.SetLayerMask(layers);
            }
            Hide();
        }

        public void PrepareThrow(Vector2 origin, Vector2 destination)
        {
            gameObject.SetActive(true);
            _sprite.enabled = false;
            rb.position = origin;
            SetLine(destination);
        }

        public void Shoot(Vector2 destination, Action completed)
        {
            _sprite.enabled = true;
            MoveTo(destination, ShootingSetting.settings, completed);
        }

        public void WarnReturn(Vector2 destination) => SetLine(destination);

        public void Returning(Vector2 destination, Action completed)
        {
            MoveTo(destination, GetSetting.settings, () =>
            {
                transform.position = new Vector3(destination.x, destination.y, transform.position.z);
                completed();
            });
        }

        public void Hide()
        {
            attackLine.enabled = false;
            gameObject.SetActive(false);
        }

        private void SetLine(Vector2 destination)
        {
            attackLine.useWorldSpace = true;
            attackLine.widthMultiplier = _box.size.y * Mathf.Abs(transform.lossyScale.y);
            attackLine.positionCount = 2;
            float z = transform.position.z;
            Vector2 origin = rb.position;
            attackLine.SetPosition(0, new Vector3(origin.x, origin.y, z));
            attackLine.SetPosition(1, new Vector3(destination.x, destination.y, z));
            attackLine.enabled = true;
        }

        private void MoveTo(Vector2 destination, TweenSettings settings, Action completed)
        {
            attackLine.enabled = false;
            Vector2 origin = rb.position;
            Vector2 direction = destination - origin;
            if (direction != Vector2.zero)
                rb.rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            _isAttacked = false;
            settings.updateType = UpdateType.FixedUpdate;
            _moveTween = Tween.Custom(this, origin, destination, settings,
                    (hairpin, position) => hairpin.MoveAndAttack(position))
                .OnComplete(completed);
        }

        private void MoveAndAttack(Vector2 position)
        {
            if (!_isAttacked)
            {
                int count = _box.Overlap(_playerFilter, _overlaps);
                for (int i = 0; i < count && !_isAttacked; i++)
                    TryAttack(_overlaps[i]);

                Vector2 displacement = position - rb.position;
                float distance = displacement.magnitude;
                if (!_isAttacked && distance > 0f)
                {
                    count = _box.Cast(displacement / distance, _playerFilter, _hits, distance);
                    for (int i = 0; i < count && !_isAttacked; i++)
                        TryAttack(_hits[i].collider);
                }
            }

            rb.position = position;
        }

        private void TryAttack(Collider2D hit)
        {
            var damageable = hit.GetComponentInParent<IDamageable>();
            if (damageable == null || damageable != _player)
                return;

            _isAttacked = true;
            damageable.GetDamage(_atkData.Damage);
        }

        private void OnDisable()
        {
            if (_moveTween.isAlive)
                _moveTween.Stop();

            attackLine.enabled = false;
        }
    }
}
