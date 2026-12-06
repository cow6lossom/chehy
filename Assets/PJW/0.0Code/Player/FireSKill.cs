using System.Collections;
using Tyu.Scripts.SO;
using UnityEngine;

public class FireSKill : SkillBase
{
    [SerializeField] private AttackSettingSO attackData;
    //스킬 공격력,공격 범위 등이 저장된 SO

    [SerializeField] private int attackCount = 5;
    //스킬이 실행되는 동안 공격할 횟수

    [SerializeField] private float interval = 0.5f;
    //각각의 공격 사이에 기다리는 시간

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

        //attackCount만큼 공격 반복
        for(int i = 0; i < attackCount; i++)
        {
            //SO에 설정된 공격 데이터를 전달하여 공격 실행
            //기존  PlayerAttack의 공격 기능을 재사용함
            context.Attack.SkillAttack(attackData);

            yield return new WaitForSeconds(interval);
        }
    }
}
