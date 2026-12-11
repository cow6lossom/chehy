using System.Collections;
using System.Collections.Generic;
using Tyu.Scripts.Modules;
using UnityEngine;

public enum Skill
{
    // Unity 에셋에 저장된 스킬 번호를 유지한다.
    A1 = 0,
    A3 = 2,
    A4 = 3,
    A5 = 4
}
public class PlayerSkill : MonoBehaviour
{
    [field: SerializeField] public Skill currentskill { get; private set; }
    
    [SerializeField] private InteractModule interactModule;
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private ItemHandler itemHandler;

    private bool isPlayingSkill;
    //스킬 실행 여부

    private SkillContext context;
    //플레이어 컴포넌트에서 연결하여 받아오기(이동,공격,체력,애니매이션)사용하기 위해서

    private SkillBase[] skills;
    //전체 스킬 저장

    private Dictionary<Skill, float> coolTimes = new();
    //스킬 별로 사용 가능한 시간 저장

    private Coroutine skillRoutine;

    private Skill startingSkill;
    private readonly List<Skill> ownedSkills = new List<Skill>();
    public IReadOnlyList<Skill> OwnedSkills => ownedSkills;

    public void UnlockSkill(Skill skill)
    {
        if (!ownedSkills.Contains(skill))
            ownedSkills.Add(skill);
    }

    public SkillBase GetSkill(Skill type)
    {
        foreach (SkillBase skill in skills)
            if (skill.SkillType == type)
                return skill;

        return null;
    }

    private void Awake()
    {
        startingSkill = currentskill;
        UnlockSkill(startingSkill);
    }
        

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

        if(coolTimes.TryGetValue(currentskill,out float endTime))
        {
            if (Time.time < endTime) return;
        }

        foreach(SkillBase skill in skills)
        {
            if (skill.SkillType != currentskill)
                continue;
            //현제 내가 실행하고 싶은 타입이 아니라면 실행하지 않기

            coolTimes[currentskill] = Time.time + skill.CoolTime;


            skillRoutine = StartCoroutine(RunSkill(skill));
            return;
            //코르팀으로 되어있는 스킬 실행하기
        }
    }

    private IEnumerator RunSkill(SkillBase skill)
    {
        context.Heatlh.DashCompo.CancelDash();

        isPlayingSkill = true;
        //스킬 실행중이라고 변수에 값할당하기

        context.State.SetState(false, false, false, false);
        //플레이어 행동 제한

        PassiveEvents.RaiseSkillUsed();
        //선택된 패시브 실행하기

        yield return skill.Excute(context);
        //선택된 스킬 실행

        EndSkill();
    }

    private void EndSkill()
    {
        if (!isPlayingSkill) return;

        context.Move.EndSKillMove();

        context.Heatlh.SetGurard(false);

        context.State.ResetState();

        isPlayingSkill = false;

        skillRoutine = null;
    }

    public void CancelSkill()
    {
        if(skillRoutine != null)
            StopCoroutine(skillRoutine);

        EndSkill();
    }

    public void SkillChange(Skill skill)
    {
        if(isPlayingSkill) return;

        currentskill = skill;
    }
    //스킬 사용중이면 바꾸지못하게하고 현제 실행하려고하는 스킬 실행

    private void OnDisable()
    {
        CancelSkill();
    }

    public void InteractPressed()
    {
        if (interactModule == null) return;
        
        interactModule.TryInteract();
    }

    public void BagToggled()
    {
        if (inventoryUI == null) return;
        
        inventoryUI.ToggleInventory();
    }

    public void ItemUsed()
    {
        if (itemHandler == null) return;
        itemHandler.UseItem();
    }

    public void ItemThrow()
    {
        if (itemHandler == null) return;
        itemHandler.DropItem();

    }
    
    public void ResetForNewRun()
    {
        CancelSkill();

        coolTimes.Clear();
        currentskill = startingSkill;
        ownedSkills.Clear();
        UnlockSkill(startingSkill);

        itemHandler?.ResetItem();
    }
    
}
