using System;
using Tyu.Scripts;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Tyu.Modules;
using Tyu.Scripts.SO;
using Tyu.Scripts.Modules;
using UnityEngine.LowLevel;

public class Player : HealthModule, IDamageable
{
    public PlayerActionState ActionState { get; private set; }
    //플레이어에서 움직임,공격,대시,스킬 사용 여부를 설정할수있게 PlayerActionState를 갖게해줌

    [SerializeField] private float health = 100f;

    public Input InputCompo {  get; private set; }

    public PlayerMovment MoveCompo { get; private set; }

    public PlayerAttack AttackCompo { get; private set; }

    public PlayerSkill SkillCompp { get; private set; }

    public Animator animator;

    private void Awake()
    {
        ActionState = new PlayerActionState();
        //플레이어의 움직임을 조작할수있는 객체를 만들기

        InputCompo = GetComponentInChildren<Input>();

        MoveCompo = GetComponentInChildren<PlayerMovment>();

        MoveCompo.InitActionState(ActionState);

        animator = GetComponent<Animator>();
            
        AttackCompo = GetComponentInChildren<PlayerAttack>();

        SkillCompp = GetComponentInChildren<PlayerSkill>();

        SkillCompp.Init(MoveCompo, AttackCompo);

        // 플레이어도 공용 HealthModule 이벤트/체력바를 사용한다.
        if (MaxHp <= 0f)
            MaxHp = Mathf.Max(1f, health);
        _currentHp = MaxHp;
    }


    private void OnEnable()
    {
        InputCompo.OnMoved += MoveCompo.SetMoveDir;

        InputCompo.OnAttacked += AttackCompo.Attack;

        //대시 관련 구독
        InputCompo.Dashed += SkillCompp.Dash;

        //스킬 관련 구독
        InputCompo.OnSkillUsed += SkillCompp.UseSkill;

        //상호작용 관련 구독
        //InputCompo.OnlnteractPressed += SkillCompp.InteractPressed;

        //주머니에 넣기 구독
        //InputCompo.OnBagToggled += SkillCompp.BagToggled;

        //아이템 사용하기 구독
        //InputCompo.OnItemUsed += SkillCompp.ItemUsed;

        //아이템 버리기 구독
        //InputCompo.OnItemThrow += SkillCompp.ItemThrow;
    }

    private void Update()
    {
        SetMoveAnimation(InputCompo.Dir,InputCompo.LastDir);
        AttackCompo.transform.rotation = Quaternion.Euler(0, 0, InputCompo.mouseAngle);
    }

    public override void GetDamage(float damage)
    {
        float previousHp = _currentHp;

        base.GetDamage(damage);

        float actualDamage = previousHp - _currentHp;

        health = _currentHp;

        if (actualDamage > 0)
        {
            PassiveEvents.RaiseBeingHit(actualDamage);
            PassiveEvents.RaiseHealthLost(actualDamage);
        }

        if (_currentHp <= 0f)
        {
            // 씬을 유지하는 플레이어이므로 여기서 오브젝트를 파괴하지 않는다.
            // 게임 오버 흐름에서 입력/화면 전환을 담당한다.
            enabled = false;
        }
    }

    public void SetMoveAnimation(Vector2 direction,Vector2 lasdirection)
    {
        bool isMoving = direction.sqrMagnitude > 0.01f;

        animator.SetBool("IsMoving", isMoving);

        if (!isMoving) return;

        animator.SetFloat("MoveX", lasdirection.x);
        animator.SetFloat("MoveY", lasdirection.y);
    }


    private void OnDisable()
    {
        InputCompo.OnMoved -= MoveCompo.SetMoveDir;

        InputCompo.OnAttacked -= AttackCompo.Attack;

        InputCompo.Dashed -= SkillCompp.Dash;
        InputCompo.OnSkillUsed -= SkillCompp.UseSkill;

        //PlayerDeadCountManger.instance.Count();
    }
}
