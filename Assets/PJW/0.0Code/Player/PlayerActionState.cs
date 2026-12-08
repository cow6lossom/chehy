using UnityEngine;

public class PlayerActionState
//PlayerActionState를 C# class로 만듬이유는 MonoBehavior에 있는 Unity내장함수에 기능이 필요없기때문이다.
//Player에 bool값을 만들어 조정하면 되는거 아니냐 라고 생각한다면 Player너무 많은 변수가 이미있기때문에 이렇게 따로 빼낸것이다.
//단일 책임을 지키기 위해서도 그렇다.
//Player는 각각의 컴포넌트를 연결과 행동을 실행 책임을 가지고 있다. = 엄밀하게 따지면 Player에도 실행과 연결은 책임이 부터있어 완벽하게 단일체계원칙을 지키는 못한다.
//Player에게는 행동 여부를 설정하는 책임은 없다.
{
    public bool CanMove { get; private set; } = true;


    public bool CanAttack { get; private set; } = true;

 
    public bool CanDash { get; private set; } = true;


    public bool CanUseSkill { get; private set; } = true;

    //public bool 프로퍼티명 { get; private set;} = 기본값을 지정;


    public void SetState (bool canMove, bool canAttack, bool canDash, bool canUseSkill)
    //위 프로퍼티를 이용해서 값을 무분별하게 수정하는걸 방지하기
    //함수만으로 값을 수정할수있게 하기
    {
        this.CanMove = canMove;
        
        this.CanAttack = canAttack;

        this.CanDash = canDash;

        this.CanUseSkill = canUseSkill;
    }
    
    public void ResetState()
    //처음에는 무조건적으로 모든행동이 가능하기 때문에 매번 true true true true를 할당하는것을 메서드로 만들기 귀찮음 해결
    {
        SetState(true, true, true, true);
    }
}
