using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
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

        if (!isMoving) return;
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
        direction = GetFourDirection(direction);

        _animator.SetFloat("ActionX", direction.x);
        _animator.SetFloat("ActionY", direction.y);

        if (count == 1)
            _animator.SetTrigger("Attack1");

        else if (count == 2)
            _animator.SetTrigger("Attack2");
    }

    //Dash관련 애니매이션 설정 메서드
    public void Play(Vector2 direction)
    {
        _animator.SetFloat("ActionX", direction.x);
        _animator.SetFloat("ActionY", direction.y);

        _animator.SetTrigger("Dash");
    }

    public void PlayHit(Vector2 direction)
    {
        _animator.SetFloat("ActionX", direction.x);
        _animator.SetFloat("ActionY", direction.y);

        _animator.SetTrigger("Hit");
    }

    public void PlayDeath()
    {
        _animator.SetBool("IsDead", true);
        _animator.SetTrigger("Death");
    }

    private void LateUpdate()
    {
        bool isMoving = _animator.GetBool("IsMoving");

        if (isMoving)
        {
            // 이동 Blend Tree에 좌우 클립이 따로 있으므로 뒤집지 않는다.
            spriteRenderer.flipX = false;
            return;
        }
        
        var state = _animator.GetCurrentAnimatorStateInfo(0);

        spriteRenderer.flipX =  _animator.GetFloat("ActionX") > 0;
    }
    
    public void ResetAnimation()
    {
        _animator.Rebind();
        _animator.Update(0f);

        spriteRenderer.flipX = false;
    }
}