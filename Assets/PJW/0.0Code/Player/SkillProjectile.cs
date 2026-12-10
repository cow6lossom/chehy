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
        if (collision.CompareTag("Border"))
        {
            Destroy(gameObject);
            return;
        }
        
        // 보스의 피격 Collider가 자식 오브젝트에 있어도 부모의 IDamageable을 찾는다.
        IDamageable target = collision.GetComponentInParent<IDamageable>();

        // 발사자인 플레이어와 피해를 받을 수 없는 오브젝트는 무시한다.
        if (target == null || target is Player)
            return;

        target.GetDamage(damage);
        Destroy(gameObject);
    }
}
