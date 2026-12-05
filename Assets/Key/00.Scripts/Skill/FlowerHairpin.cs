using System.Collections.Generic;
using Tyu.Scripts;
using UnityEngine;

namespace Key._00.Scripts.Skill
{
    public class FlowerHairpin : MonoBehaviour
    {
        [SerializeField] private ParticleSystem ps;
        [SerializeField, Min(0f)] private float delay;
        [SerializeField, Min(0f)] private float warningDuration = 1.5f;

        private readonly Dictionary<uint, (Vector2 Position, float Radius)> _warningMarks = new();
        private ParticleSystem.Particle[] _particles;
        private bool _showingWarning;

        public float WarningDuration => warningDuration;

        public void ShowWarning(Vector3 center)
        {
            Clear();
            transform.position = center;
            ps.time = 0f;

            var emission = ps.emission;
            var burst = emission.GetBurst(0);
            burst.time = delay;
            emission.SetBurst(0, burst);

            _showingWarning = true;
            ps.Play();
        }

        private void LateUpdate()
        {
            if (_showingWarning)
                RecordWarningMarks();
        }

        private void RecordWarningMarks()
        {
            var main = ps.main;
            if (_particles == null || _particles.Length < main.maxParticles)
                _particles = new ParticleSystem.Particle[main.maxParticles];

            int count = ps.GetParticles(_particles);
            var space = main.simulationSpace switch
            {
                ParticleSystemSimulationSpace.Local => ps.transform,
                ParticleSystemSimulationSpace.Custom => main.customSimulationSpace,
                _ => null
            };
            for (int i = 0; i < count; i++)
            {
                var particle = _particles[i];
                Vector2 position = space == null ? particle.position : space.TransformPoint(particle.position);
                float radius = particle.GetCurrentSize(ps) * ps.trigger.radiusScale * 0.5f;
                // Keep each warned spot even if the particle hands it off to a sub-emitter before the hit.
                _warningMarks.TryAdd(particle.randomSeed, (position, radius));
            }
        }

        public void Strike(Transform player, float damage)
        {
            RecordWarningMarks();
            _showingWarning = false;

            var damageable = player.GetComponentInParent<IDamageable>();
            if (damageable is not Component target)
                return;

            Physics2D.SyncTransforms();
            var colliders = target.GetComponentsInChildren<Collider2D>();
            foreach (var mark in _warningMarks.Values)
            {
                foreach (var collider in colliders)
                {
                    if (!collider.enabled || (collider.ClosestPoint(mark.Position) - mark.Position).sqrMagnitude > mark.Radius * mark.Radius)
                        continue;

                    damageable.GetDamage(damage);
                    return;
                }
            }
        }

        public void Clear()
        {
            _showingWarning = false;
            _warningMarks.Clear();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
