using System.Collections;
using UnityEngine;

public class ShellSkill : SkillBase
{
    [SerializeField] private float duration = 3f;

    //A4스킬 설정하기
    public override Skill SkillType => Skill.A4;

    public override IEnumerator Excute(SkillContext context)
    {
        context.Heatlh.SetGurard(true);//방어상태 활성화

        try
        {
            yield return new WaitForSeconds(duration);
        }
        finally
        {
            context.Heatlh.SetGurard(false);//시간지나면 방어상태 비활성화
        }
    }
}
