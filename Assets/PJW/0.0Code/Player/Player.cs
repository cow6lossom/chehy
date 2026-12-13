using System;
using System.Collections;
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
    [SerializeField, Min(0f)] private float hitStunDuration = 0.22f;

    public event Action<Vector2, int> OnBasicAttackStarted;
    public event Action<Transform> OnParrySucceeded;
    public event Action OnHealed;

    private float dashBufferDuration;
    private float dashBufferExpiresAt = float.NegativeInfinity;
    private Vector2 bufferedDashDirection;
    private Coroutine hitStunRoutine;
    private bool isHitStunned;
    private bool canMoveBeforeHit;
    private bool canAttackBeforeHit;
    private bool canDashBeforeHit;
    private bool canUseSkillBeforeHit;
    private float shellParryExpiresAt = float.NegativeInfinity;
    private Coroutine temporaryMaxHealthRoutine;
    private float activeMaxHealthBonus;
    private CapsuleCollider2D bodyCollider;

    public Vector2 GroundPosition => bodyCollider != null
        ? (Vector2)bodyCollider.transform.TransformPoint(bodyCollider.offset - Vector2.up * (bodyCollider.size.y * 0.5f))
        : (Vector2)transform.position;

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
        bodyCollider = GetComponent<CapsuleCollider2D>();
        //플레이어의 움직임을 조작할수있는 객체를 만들기

        // 튜토리얼에서 비활성화된 상태로 넘어와도 자식 컴포넌트를 찾는다.
        InputCompo = GetComponentInChildren<Input>(true);

        MoveCompo = GetComponentInChildren<PlayerMovment>(true);

        MoveCompo.InitActionState(ActionState, InputCompo);

        AttackCompo = GetComponentInChildren<PlayerAttack>(true);

        AnimationCompo = GetComponentInChildren<PlayerAnimation>(true);

        SkillCompo = GetComponentInChildren<PlayerSkill>(true);
        
        ItemEffect = GetComponentInChildren<PlayerItemEffect>(true);

        SkillCompo.Init(this);

        DashCompo = GetComponentInChildren<PlayerDash>(true);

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

        Vector2 direction = worldPos - GroundPosition;

        return direction.normalized;
    }

    //스킬 관련 메서드
    private void HandleAttack()
    //일반 공격 가능 여부 확인하고 공격하는 메서드
    {
        if (!ActionState.CanAttack || !AttackCompo.CanStartAttack) return;

        Vector2 direction = GetAttackDirection();
        Vector2 ground = GroundPosition;
        AttackCompo.transform.position = new Vector3(ground.x, ground.y, AttackCompo.transform.position.z);
        if (direction.sqrMagnitude > 0.001f)
            AttackCompo.transform.rotation = Quaternion.Euler(0f, 0f,
                Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        OnBasicAttackStarted?.Invoke(direction, AttackCompo.NextAttackCombo);
        AttackCompo.Attack(direction);
    }

    private void HandleDash()
    //대시 가능 여부 확인하고 실행하는 메서드
    {
        Vector2 dashDirection = InputCompo.Dir;

        // 현재 이동 입력이 없으면 대시 이동과 애니메이션을 모두 실행하지 않는다.
        if (dashDirection.sqrMagnitude <= 0.01f)
        {
            dashDirection = InputCompo.LastDir.sqrMagnitude > 0.01f ? InputCompo.LastDir : Vector2.down;
        }

        if (ActionState.CanDash && DashCompo.HasAvailableDash)
        {
            dashBufferExpiresAt = float.NegativeInfinity;
            DashCompo.Dash(dashDirection);
        }
        else if (dashBufferDuration > 0f && _currentHp > 0f)
        {
            bufferedDashDirection = dashDirection;
            dashBufferExpiresAt = Time.time + dashBufferDuration;
        }
    }

    public void SetDashBufferDuration(float duration)
    {
        dashBufferDuration = duration;
        dashBufferExpiresAt = float.NegativeInfinity;
    }

    private void HandlSkill()
    //스킬 사용 여부 확인하고 실행하는 메서드
    {
        if (!ActionState.CanUseSkill) return;

        SkillCompo.UseSkill();
    }


    private void Update()
    {
        if (InputCompo.IsPanelInputBlocked)
            dashBufferExpiresAt = float.NegativeInfinity;

        if (dashBufferExpiresAt >= Time.time && ActionState.CanDash && DashCompo.HasAvailableDash && _currentHp > 0f)
        {
            dashBufferExpiresAt = float.NegativeInfinity;
            DashCompo.Dash(bufferedDashDirection);
        }

        Vector2 direction = ActionState.CanMove ? InputCompo.Dir : Vector2.zero;
        //움직일수있는지에 따라서 애니매이션에 할당되는 Dir을 다르게한다.(삼항 연산자 사용)

        AnimationCompo.SetMoveAnimation(direction, InputCompo.LastDir);
       
        //전에 값을 저장한걸 받아와서 input에서 그리고 받아온 값으로 AnimationCompo에 값 할당

        AttackCompo.transform.rotation = Quaternion.Euler(0, 0, InputCompo.mouseAngle);
    }


    public override void GetDamage(float damage)
    {
        if (damage <= 0f || _currentHp <= 0f)
            return;
        if (DashCompo.TryParry())
        {
            OnParrySucceeded?.Invoke(HitSource);
            return;
        }
        if (DashCompo.IsDashing) return;
        //여기 패링

        if (TryConsumeShellParry()) return;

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
            CancelHitStun(false);
            SkillCompo.CancelSkill();
            DashCompo.CancelDash();

            ActionState.SetState(false, false, false, false);

            MoveCompo.StopMove();

            AnimationCompo.PlayDeath();

            
            // 씬을 유지하는 플레이어이므로 여기서 오브젝트를 파괴하지 않는다.
            // 게임 오버 흐름에서 입력/화면 전환을 담당한다.
            enabled = false;
        }
        else if (actualDamage > 0)
        {
            PassiveEvents.RaiseBeingHit(actualDamage);
            PassiveEvents.RaiseHealthLost(actualDamage);

            BeginHitStun();
        }
    }

    private void BeginHitStun()
    {
        // 피격 당했을때
        if (!isHitStunned)
        {
            // 스킬은 ActionState를 잠근 채 실행되므로, 먼저 정상 종료해 행동 상태를 복구한다.
            // 그 다음 상태를 저장해야 경직 종료 시 오래된 false 값이 다시 적용되지 않는다.
            SkillCompo.CancelSkill();
            DashCompo.CancelDash();

            canMoveBeforeHit = ActionState.CanMove;
            canAttackBeforeHit = ActionState.CanAttack;
            canDashBeforeHit = ActionState.CanDash;
            canUseSkillBeforeHit = ActionState.CanUseSkill;
            isHitStunned = true;
        }

        ActionState.SetState(false, false, false, false);
        MoveCompo.SetMoveDir(Vector2.zero);
        MoveCompo.StopMove();
        AnimationCompo.ForceIdle(InputCompo.LastDir);

        if (hitStunRoutine != null)
            StopCoroutine(hitStunRoutine);

        hitStunRoutine = StartCoroutine(HitStunRoutine());
    }

    private IEnumerator HitStunRoutine() //피격 당했을때 몇초 피격 delay주기
    {
        yield return new WaitForSecondsRealtime(hitStunDuration);

        hitStunRoutine = null;

        if (_currentHp <= 0f)
        {
            isHitStunned = false;
            yield break;
        }

        ActionState.SetState(
            canMoveBeforeHit,
            canAttackBeforeHit,
            canDashBeforeHit,
            canUseSkillBeforeHit);

        Vector2 moveDirection = canMoveBeforeHit
            ? InputCompo.Dir
            : Vector2.zero;

        AnimationCompo.ResumeLocomotion(
            moveDirection,
            InputCompo.LastDir);

        isHitStunned = false;
    }

    private void CancelHitStun(bool restorePreviousState)
    {
        if (hitStunRoutine != null)
        {
            StopCoroutine(hitStunRoutine);
            hitStunRoutine = null;
        }

        if (isHitStunned && restorePreviousState && ActionState != null)
        {
            ActionState.SetState(
                canMoveBeforeHit,
                canAttackBeforeHit,
                canDashBeforeHit,
                canUseSkillBeforeHit);
        }

        isHitStunned = false;
    }

    public void SetGurard(bool value)
    {
        IsGuarding = value;
    }

    public void ActivateShellParry(float duration)
    {
        shellParryExpiresAt = Time.time + Mathf.Max(0f, duration);
    }

    private bool TryConsumeShellParry()
    {
        if (Time.time > shellParryExpiresAt)
            return false;

        shellParryExpiresAt = float.NegativeInfinity;
        OnParrySucceeded?.Invoke(HitSource);
        return true;
    }

    public void Heal(float amount)
    {
        // 사망 상태이거나 올바르지 않은 회복량이면 회복하지 않는다.
        if (_currentHp <= 0f || amount <= 0f) return;

        // 공용 회복 함수를 사용해 HP를 제한하고 OnHpChanged 이벤트도 발생시킨다.
        HealHp(amount);

        //기존 체력 변수에 동기화 하기
        health = _currentHp;
    }

    public override void HealHp(float value)
    {
        float previous = _currentHp;
        base.HealHp(value);
        if (previous > 0f && _currentHp > previous)
            OnHealed?.Invoke();
    }

    public void ApplyTemporaryMaxHealthBonus(float amount, float duration)
    {
        ClearTemporaryMaxHealthBonus();

        activeMaxHealthBonus = Mathf.Max(0f, amount);
        MaxHp += activeMaxHealthBonus;
        HealHp(0f);
        temporaryMaxHealthRoutine = StartCoroutine(
            TemporaryMaxHealthRoutine(Mathf.Max(0f, duration)));
    }

    private IEnumerator TemporaryMaxHealthRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        temporaryMaxHealthRoutine = null;
        RemoveTemporaryMaxHealthBonus();
    }

    private void ClearTemporaryMaxHealthBonus()
    {
        if (temporaryMaxHealthRoutine != null)
        {
            StopCoroutine(temporaryMaxHealthRoutine);
            temporaryMaxHealthRoutine = null;
        }

        RemoveTemporaryMaxHealthBonus();
    }

    private void RemoveTemporaryMaxHealthBonus()
    {
        if (activeMaxHealthBonus <= 0f) return;

        MaxHp = Mathf.Max(1f, MaxHp - activeMaxHealthBonus);
        activeMaxHealthBonus = 0f;
        _currentHp = Mathf.Min(_currentHp, MaxHp);
        HealHp(0f);
        health = _currentHp;
    }

    private void OnDisable()
    {
        dashBufferExpiresAt = float.NegativeInfinity;
        CancelHitStun(_currentHp > 0f);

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
    
    public void ResetForRetry() //재전투를 위한 초기화
    {
        CancelHitStun(false);
        SkillCompo.CancelSkill();
        DashCompo.CancelDash();
        AttackCompo.ResetCombo();

        ClearTemporaryMaxHealthBonus();
        shellParryExpiresAt = float.NegativeInfinity;

        // 최대 체력까지 회복하면서 체력 UI가 갱신되도록 OnHpChanged도 발생시킵니다.
        HealHp(MaxHp);
        health = _currentHp;

        ActionState.ResetState();
        ItemEffect?.ResetEffects();

        MoveCompo.SetMoveDir(Vector2.zero);
        MoveCompo.StopMove();

        IsGuarding = false;
        AnimationCompo.ResetAnimation();

        enabled = true;
    }
    
    public void ResetForNewRun()//아예 게임 재 시작을 위한 초기화
    {
        CancelHitStun(false);
        ClearTemporaryMaxHealthBonus();
        shellParryExpiresAt = float.NegativeInfinity;
        _currentHp = MaxHp;
        health = _currentHp;

        SkillCompo.CancelSkill();
        SkillCompo.ResetForNewRun();

        DashCompo.CancelDash();
        AttackCompo.ResetCombo();

        ActionState.ResetState();
        ItemEffect?.ResetEffects();

        MoveCompo.SetMoveDir(Vector2.zero);
        MoveCompo.StopMove();

        IsGuarding = false;

        AnimationCompo.ResetAnimation();

        enabled = true;
    }
}
