using Tyu.Scripts;
using Unity.Cinemachine;
using UnityEngine;

public class SkillProjectile : MonoBehaviour
{
    private float damage;

    public void Init(float damage)
    {
        this.damage = damage;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Enemy"))
            return;
        
        if(collision.TryGetComponent<IDamageable>(out var target))
        {
            target.GetDamage(damage);

            Destroy(gameObject);
        }
    }
}
