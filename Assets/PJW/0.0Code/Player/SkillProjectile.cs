using Tyu.Scripts;
using Unity.Cinemachine;
using UnityEngine;

public class SkillProjectile : MonoBehaviour
{
    private float damage;
    private Material trailMaterial;

    private void Awake()
    {
        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail == null)
            trail = gameObject.AddComponent<TrailRenderer>();

        trail.time = 0.28f;
        trail.startWidth = 0.22f;
        trail.endWidth = 0f;
        trail.startColor = new Color(1f, 0.45f, 0.7f, 0.9f);
        trail.endColor = new Color(1f, 0.8f, 0.9f, 0f);
        trail.numCornerVertices = 3;
        trail.numCapVertices = 3;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            trailMaterial = new Material(shader);
            trail.material = trailMaterial;
        }
    }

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

        // 일반 벽이나 지형 콜라이더에도 닿으면 사라진다.
        if (target == null && !collision.isTrigger)
        {
            Destroy(gameObject);
            return;
        }

        // 발사자인 플레이어와 피해를 받을 수 없는 오브젝트는 무시한다.
        if (target == null || target is Player)
            return;

        target.GetDamage(damage);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (trailMaterial != null)
            Destroy(trailMaterial);
    }
}
