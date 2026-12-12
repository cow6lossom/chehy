using System.Collections;
using Tyu.Scripts.SO;
using UnityEngine;

public class ThrowSkill : SkillBase
{
    [SerializeField] private AttackSettingSO attackData;
    [SerializeField] private Rigidbody2D bullet;

    [SerializeField] private float speed = 10f;

    public override Skill SkillType => Skill.A2;

    public override IEnumerator Excute(SkillContext context)
    {
        Vector2 direction = context.Heatlh.GetAttackDirection();
        //플레이어의 이전 방향을 받아와서 투사체의 방향에 할당하기 위한 변수

        if (direction == Vector2.zero)
            direction = Vector2.down;
        //이전 벡터가 없다면 기본값으로 vector2.down = (0,-1)할당하기


        //임시 공격 애니매이션 실행하기 단지 임시임 실행되는 애니매이션은 공격 1타 애니매이션
        context.Animation.PlayAttack(direction,1);

        yield return new WaitForSeconds(0.3f);

        //투사체 생성하기
        Rigidbody2D projectile = Instantiate(bullet, context.Heatlh.transform.position, Quaternion.identity);

        SkillProjectile skillProjectile = projectile.GetComponent<SkillProjectile>();
        skillProjectile.Init(context.Attack.BaseDamage * 1.8f);

        //투사체 이동
        projectile.linearVelocity = direction * speed;

        yield return new WaitForSeconds(0.5f);
    }
}
