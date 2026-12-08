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

    public PlayerAnimation AnimationCompo { get; private set; }

    public PlayerSkill SkillCompo { get; private set; }

    public PlayerDash DashCompo { get; private set; }
    
    public PlayerItemEffect ItemEffect { get; private set; }

    //방어상태인지 확인하는 메서드
    public bool IsGuarding { get; private set; }
    

    private void Awake()
    {
        ActionState = new PlayerActionState();
        //플레이어의 움직임을 조작할수있는 객체를 만들기

        InputCompo = GetComponentInChildren<Input>();

        MoveCompo = GetComponentInChildren<PlayerMovment>();

        MoveCompo.InitActionState(ActionState);

        AttackCompo = GetComponentInChildren<PlayerAttack>();

        AnimationCompo = GetComponentInChildren<PlayerAnimation>();

        SkillCompo = GetComponentInChildren<PlayerSkill>();
        
        ItemEffect = GetComponentInChildren<PlayerItemEffect>();

        SkillCompo.Init(this);

        DashCompo = GetComponentInChildren<PlayerDash>();

        DashCompo.Init(MoveCompo, AnimationCompo);

        AttackCompo.Init(AnimationCompo);
        

        // 플레이어도 공용 HealthModule 이벤트/체력바를 사용한다.
        if (MaxHp <= 0f)
            MaxHp = Mathf.Max(1f, health);
        _currentHp = MaxHp;
    }


    private void OnEnable()
    {
        //이동방향 전달받아서 실행하는 이벤트
        InputCompo.OnMoved += MoveCompo.SetMoveDir;

        //행동(공격,스킬,대시) 검사 후 실행
        InputCompo.OnAttacked += HandleAttack;
        InputCompo.Dashed += HandleDash;
        InputCompo.OnSkillUsed += HandlSkill;
        
        MoveCompo.SetMoveDir(InputCompo.Dir);
        

        //상호작용 관련 구독
        InputCompo.OnlnteractPressed += SkillCompo.InteractPressed;

        //주머니에 넣기 구독
        InputCompo.OnBagToggled += SkillCompo.BagToggled;

        //아이템 사용하기 구독
        InputCompo.OnItemUsed += SkillCompo.ItemUsed;

        //아이템 버리기 구독
        InputCompo.OnItemThrow += SkillCompo.ItemThrow;
    }
    public Vector2 GetAttackDirection()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();

        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        Vector2 direction = worldPos - (Vector2)transform.position;

        return direction.normalized;
    }

    //스킬 관련 메서드
    private void HandleAttack()
    //일반 공격 가능 여부 확인하고 공격하는 메서드
    {
        if (!ActionState.CanAttack) return;

        AttackCompo.Attack(GetAttackDirection());
    }

    private void HandleDash()
    //대시 가능 여부 확인하고 실행하는 메서드
    {
        if (!ActionState.CanDash) return;

        DashCompo.Dash(InputCompo.LastDir);
    }

    private void HandlSkill()
    //스킬 사용 여부 확인하고 실행하는 메서드
    {
        if (!ActionState.CanUseSkill) return;

        SkillCompo.UseSkill();
    }


    private void Update()
    {
        Vector2 direction = ActionState.CanMove ? InputCompo.Dir : Vector2.zero;
        //움직일수있는지에 따라서 애니매이션에 할당되는 Dir을 다르게한다.(삼항 연산자 사용)

        AnimationCompo.SetMoveAnimation(direction, InputCompo.LastDir);
        //전에 값을 저장한걸 받아와서 input에서 그리고 받아온 값으로 AnimationCompo에 값 할당

        AttackCompo.transform.rotation = Quaternion.Euler(0, 0, InputCompo.mouseAngle);
    }


    public override void GetDamage(float damage)
    {
        if (DashCompo.IsDashing) return;
        //여기 패링

        if (ItemEffect != null && 
            ItemEffect.TryBlockDamage()) return;
        
        if (IsGuarding)
        {
            damage *= 0.5f;// 방어상태라면 데미지 반으로 줄이기
        }

        float previousHp = _currentHp;

        base.GetDamage(damage);

        float actualDamage = previousHp - _currentHp;

        health = _currentHp;

        if(_currentHp <= 0f)
        {
            SkillCompo.CancelSkill();
            DashCompo.CancelDash();

            ActionState.SetState(false, false, false, false);

            MoveCompo.StopMove();

            AnimationCompo.PlayDeath();

            PlayerDeadCountManger.instance.Count();
            
            // 씬을 유지하는 플레이어이므로 여기서 오브젝트를 파괴하지 않는다.
            // 게임 오버 흐름에서 입력/화면 전환을 담당한다.
            enabled = false;
        }
        else if (actualDamage > 0)
        {
            PassiveEvents.RaiseBeingHit(actualDamage);
            PassiveEvents.RaiseHealthLost(actualDamage);
            // 피격 애니메이션 실행
            AnimationCompo.PlayHit(InputCompo.LastDir);
        }
    }

    public void SetGurard(bool value)
    {
        IsGuarding = value;
    }

    public void Heal(float amount)
    {
        //사망상태면 회복안함
        if (_currentHp < 0f) return;

        //최대 체력이면 회복 넘어서안함
        _currentHp = Mathf.Min(_currentHp +  amount, MaxHp);

        //기존 체력 변수에 동기화 하기
        health = _currentHp;
    }

    private void OnDisable()
    {
        InputCompo.OnMoved -= MoveCompo.SetMoveDir;

        InputCompo.OnAttacked -= HandleAttack;
        InputCompo.Dashed -= HandleDash;
        InputCompo.OnSkillUsed -= HandlSkill;
        
        InputCompo.OnlnteractPressed -= SkillCompo.InteractPressed;
        InputCompo.OnBagToggled -= SkillCompo.BagToggled;
        InputCompo.OnItemUsed -= SkillCompo.ItemUsed;
        InputCompo.OnItemThrow -= SkillCompo.ItemThrow;

        MoveCompo.SetMoveDir(Vector2.zero);
        MoveCompo.StopMove();
        
    }
    
    public void ResetForRetry()
    {
        _currentHp = MaxHp;
        health = _currentHp;

        ActionState.ResetState();
        ItemEffect?.ResetEffects();

        MoveCompo.SetMoveDir(Vector2.zero);
        MoveCompo.StopMove();

        enabled = true;
    }
    
    public void ResetForNewRun()
    {
        _currentHp = MaxHp;
        health = _currentHp;

        SkillCompo.CancelSkill();
        SkillCompo.ResetForNewRun();

        DashCompo.CancelDash();

        ActionState.ResetState();
        ItemEffect?.ResetEffects();

        MoveCompo.SetMoveDir(Vector2.zero);
        MoveCompo.StopMove();

        IsGuarding = false;

        AnimationCompo.ResetAnimation();

        enabled = true;
    }
}
