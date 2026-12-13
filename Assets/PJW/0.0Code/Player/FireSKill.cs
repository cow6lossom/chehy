using System.Collections;
using Tyu.Scripts.SO;
using UnityEngine;

public class FireSKill : SkillBase
{
    [SerializeField] private AttackSettingSO attackData;
    //스킬 공격력,공격 범위 등이 저장된 SO

    [SerializeField] private float orbitRadius = 1.5f;
    [SerializeField] private float projectileRadius = 0.35f;
    [SerializeField] private float duration = 3f;
    [SerializeField] private int revolutions = 3;

    //현제 스킬을  A3으로 지정
    //PlayerSkill에서 스킬을 구분하기 위해 사용
    public override Skill SkillType => Skill.A3;

    //SkillBase의 추상 메서드를 재정의
    //PlayerSkill에서 코르틴으로 실행하는 메서드
    public override IEnumerator Excute(SkillContext context)
    {
        Vector2 direction = context.Heatlh.InputCompo.LastDir;

        //임시로 공격 1타 애니매이션 실행
        context.Animation.PlayAttack(direction,1);

        OrbitingSkillProjectile.Create(
            context.Heatlh.transform,
            context.Attack.BaseDamage,
            orbitRadius,
            projectileRadius,
            duration,
            revolutions);

        // 투사체는 독립적으로 3초 동안 유지되므로 플레이어 조작은 빠르게 돌려준다.
        yield return new WaitForSeconds(0.2f);
    }
}
