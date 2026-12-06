using MoreMountains.Tools;
using System.Collections;
using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.InputSystem;
public enum Skill
{
    A1, A2, A3, A4, A5
}
public class PlayerSkill : MonoBehaviour
{
    [field: SerializeField] public Skill currentskill { get; private set; }

    private bool isPlayingSkill;
    //스킬 실행 여부

    private SkillContext context;
    //플레이어 컴포넌트에서 연결하여 받아오기(이동,공격,체력,애니매이션)사용하기 위해서

    private SkillBase[] skills;
    //전체 스킬 저장

    public void Init(Player player)
    {
        context = new SkillContext(player);
        //플레이어 하위의 모든 스킬 가져오기

        skills = player.GetComponentsInChildren<SkillBase>();
        //플레이어 하위의 모든 스킬 skillBase가져오기
    }

    public void UseSkill()
    {
        if (isPlayingSkill) return; //스킬 사용중인 확인하고 아니면 반환하기 아래 코드 실행하지 않음

        if (!context.State.CanUseSkill) return; //스킬 사용할 상태가 아니면 실행하지 않음

        foreach(SkillBase skill in skills)
        {
            if (skill.SkillType != currentskill)
                continue;
            //현제 내가 실행하고 싶은 타입이 아니라면 실행하지 않기

            StartCoroutine(RunSkill(skill));
            //코르팀으로 되어있는 스킬 실행하기
        }
    }

    private IEnumerator RunSkill(SkillBase skill)
    {
        isPlayingSkill = true;
        //스킬 실행중이라고 변수에 값할당하기

        context.State.SetState(false, false, false, false);
        //플레이어 행동 제한

        PassiveEvents.RaiseSkillUsed();
        //선택된 패시브 실행하기

        yield return skill.Excute(context);
        //선택된 스킬 실행

        context.State.ResetState();
        //행동 제한 해제 이동,공격,스킬 사용여부 true,true,true,true

        isPlayingSkill = false;
        //다시 변수에 값에 할당하기
    }

    public void SkillChange(Skill skill)
    {
        if(isPlayingSkill) return;

        currentskill = skill;
    }
    //스킬 사용중이면 바꾸지못하게하고 현제 실행하려고하는 스킬 실행
}
