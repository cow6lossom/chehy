using System.Collections.Generic;
using UnityEngine;

namespace Key._00.Scripts.Skill {
    public class ParticleDamage : MonoBehaviour {
        
        private float _damage;
        private ParticleSystem _ps;
        private List<ParticleSystem.Particle> particles = new();
        private Player _player;
        public void Initialize(Transform player, float damage) {
            _damage = damage;
            _ps = GetComponent<ParticleSystem>();
            _player = player.GetComponent<Player>();
            ParticleSystem.TriggerModule trigger = _ps.trigger;
            Collider2D col = player.GetComponent<Collider2D>();
            trigger.enabled = true;
            trigger.enter = ParticleSystemOverlapAction.Callback;
            trigger.inside = ParticleSystemOverlapAction.Ignore;

            if (trigger.colliderCount == 0) {
                trigger.AddCollider(col);
            }
            else {
                trigger.SetCollider(0, col);
            }
        }

        private void OnParticleTrigger() {
            int count = _ps.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, particles);

            if (count > 0) {
                _player.GetDamage(_damage);
                Debug.Log(_damage);
            }
        }
    }
}
