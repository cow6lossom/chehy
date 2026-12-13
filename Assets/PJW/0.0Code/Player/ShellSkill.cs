using System.Collections;
using UnityEngine;

public class ShellSkill : SkillBase
{
    [SerializeField] private float duration = 5f;

    //A4스킬 설정하기
    public override Skill SkillType => Skill.A4;

    public override IEnumerator Excute(SkillContext context)
    {
        context.Heatlh.ActivateShellParry(duration);
        RuntimeSkillVfx.ShowShellAura(this, context.Heatlh.transform, duration);

        // 효과는 플레이어에 남지만 스킬 시전 자체는 즉시 끝나 이동/대시가 가능하다.
        yield return null;
    }
}
