using System.Collections;
using Tyu.Scripts.SO;
using Unity.XR.OpenVR;
using UnityEngine;

public class StabSKill:SkillBase
{
    [SerializeField] private AttackSettingSO attackData;

    [SerializeField] private float duration = 0.8f;

    //스킬 지정하기  읽기용 프로퍼티
    public override Skill SkillType => Skill.A1;

    public override IEnumerator Excute(SkillContext context)
    {
        //마지막 이동 방향 가져오기 => Heatlh는 player이다.접근해서 가져오기
        Vector2 direction = context.Heatlh.GetAttackDirection();

        //공격 애니매이션 재생
        context.Animation.PlayAttack(direction, 1);

        //공격 시점까지 대시
        yield return new WaitForSeconds(0.3f);

        //기존에 공격 모듈에 저븍ㄴ해서 스킬 공격 사용해서 공격하기
        context.Attack.SkillAttack(attackData);

        //후딜레이
        yield return new WaitForSeconds(duration);
    }
}
