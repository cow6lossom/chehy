using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private static readonly int IdleStateHash = Animator.StringToHash("IDLE Blend Tree");
    private static readonly int WalkStateHash = Animator.StringToHash("Walk Blend Tree");
    private static readonly int DashStateHash = Animator.StringToHash("Dash");
    private static readonly int Attack1StateHash = Animator.StringToHash("Attack1");
    private static readonly int Attack2StateHash = Animator.StringToHash("Attack2");
    private Vector2 facing = Vector2.down;
    private int attackFrame = -1;

    public event System.Action<Vector2> OnFirstAttackImpact;

    private Vector2 firstAttackDirection;
    private bool firstAttackImpactPending;
    private Animator _animator;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private Vector2 GetFourDirection(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            return new Vector2(Mathf.Sign(direction.x), 0);

        return new Vector2(0, Mathf.Sign(direction.y));
    }

    //기본 이동 애니매이션 설정
    public void SetMoveAnimation(Vector2 direction,Vector2 lastDirection)
    {
        bool isMoving = direction.sqrMagnitude > 0.01f;
        //움직임 감지 불값변수

        _animator.SetBool("IsMoving", isMoving);
        //애니매이션에 연결하기(파라미터값 가져와서 연결하기)

        if (IsAttackPlaying() || _animator.GetCurrentAnimatorStateInfo(0).shortNameHash == DashStateHash)
            return;
        if (!isMoving)
        {
            _animator.SetFloat("ActionX", facing.x);
            _animator.SetFloat("ActionY", facing.y);
            return;
        }
        facing = lastDirection;
        //움직이지 않으면 아래 애니매이션 실행코드 실행하는 것 막기

        _animator.SetFloat("MoveX", lastDirection.x);
        _animator.SetFloat("MoveY", lastDirection.y);
        
        _animator.SetFloat(
            "ActionX",
            lastDirection.x);

        _animator.SetFloat(
            "ActionY",
            lastDirection.y);
    }

    //1타,2타 공격에 대한 애니매이션 설정 메서드
    public void PlayAttack(Vector2 direction,int count)
    {
        if (direction.sqrMagnitude < 0.001f)
            direction = facing;
        facing = GetFourDirection(direction);
        attackFrame = Time.frameCount;
        if (count is 1 or 3)
        {
            firstAttackDirection = direction;
            firstAttackImpactPending = true;
        }

        direction = GetFourDirection(direction);

        _animator.SetFloat("ActionX", direction.x);
        _animator.SetFloat("ActionY", direction.y);

        if (count is 1 or 3)
            _animator.SetTrigger("Attack1");

        else if (count == 2)
            _animator.SetTrigger("Attack2");
    }

    //Dash관련 애니매이션 설정 메서드
    public void Play(Vector2 direction)
    {
        direction = GetFourDirection(direction);

        _animator.SetFloat("ActionX", direction.x);
        _animator.SetFloat("ActionY", direction.y);

        _animator.SetTrigger("Dash");
    }

    public void FirstAttackImpact()
    {
        if (!firstAttackImpactPending)
            return;

        firstAttackImpactPending = false;
        OnFirstAttackImpact?.Invoke(firstAttackDirection);
    }

    public void PlayDeath()
    {
        _animator.SetBool("IsDead", true);
        _animator.SetTrigger("Death");
    }

    public void ForceIdle(Vector2 lastDirection)
    {
        facing = lastDirection.sqrMagnitude > 0.001f ? lastDirection : facing;
        _animator.SetBool("IsMoving", false);
        _animator.SetFloat("ActionX", facing.x);
        _animator.SetFloat("ActionY", facing.y);
        _animator.Play(IdleStateHash, 0, 0f);
        _animator.Update(0f);
    }

    public void ResumeLocomotion(Vector2 moveDirection, Vector2 lastDirection)
    {
        bool isMoving = moveDirection.sqrMagnitude > 0.01f;

        if (!isMoving)
        {
            ForceIdle(lastDirection);
            return;
        }

        _animator.SetBool("IsMoving", true);
        _animator.SetFloat("MoveX", lastDirection.x);
        _animator.SetFloat("MoveY", lastDirection.y);
        _animator.SetFloat("ActionX", lastDirection.x);
        _animator.SetFloat("ActionY", lastDirection.y);
        _animator.Play(WalkStateHash, 0, 0f);
        _animator.Update(0f);
    }

    private void LateUpdate()
    {
        var state = _animator.GetCurrentAnimatorStateInfo(0);

        if (state.shortNameHash == DashStateHash || IsAttackPlaying())
        {
            // 옆 방향 대시는 하나의 클립을 공유하므로 오른쪽 진행일 때만 반전한다.
            spriteRenderer.flipX = _animator.GetFloat("ActionX") > 0;
            return;
        }

        bool isMoving = _animator.GetBool("IsMoving");

        if (isMoving)
        {
            // 이동 Blend Tree에 좌우 클립이 따로 있으므로 뒤집지 않는다.
            spriteRenderer.flipX = false;
            return;
        }

        spriteRenderer.flipX =  _animator.GetFloat("ActionX") > 0;
    }

    
    public void ResetAnimation()
    {
        facing = Vector2.down;
        attackFrame = -1;
        firstAttackImpactPending = false;
        _animator.Rebind();
        _animator.Update(0f);

        spriteRenderer.flipX = false;
    }

    private bool IsAttackPlaying()
    {
        if (attackFrame == Time.frameCount)
            return true;

        int state = _animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
        if (_animator.IsInTransition(0))
        {
            int next = _animator.GetNextAnimatorStateInfo(0).shortNameHash;
            if (next == Attack1StateHash || next == Attack2StateHash)
                return true;
        }

        return state == Attack1StateHash || state == Attack2StateHash;
    }
}
