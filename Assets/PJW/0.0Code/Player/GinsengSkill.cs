using System.Collections;
using UnityEngine;

public class GinsengSkill : SkillBase
{
    //체력 회복량
    [SerializeField] private float healAmount = 30f;

    //스킬 시전 시간
    [SerializeField] private float duration = 1f;

    public override Skill SkillType => Skill.A5;
    //A5으로 스킬 이름 설정하기

    public override IEnumerator Excute(SkillContext context)
    {
        //스킬 시전 시간 대기
        yield return new WaitForSeconds(duration);

        //플레리어 체력회복메서드
        context.Heatlh.Heal(healAmount);
    }

}
