using System.Net.Http.Headers;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovment : MovementModule
//만들어진 MovementModule상속받아 MovementModule의 기능들을 상속받아 사용
{
    private PlayerActionState actionState;
    private Input playerInput;
    //플레이어가 움직일수있는 여부에 대한 설정 받아오기위한 객체

    private Vector2 normalDirection;
    //일반 이동 방향

    private Vector2 skillDirection;
    //스킬 이동 방향
    //움직임이 불리되어야 한다고 생각했습니다. 둘에게 영향을 주면 안된다고 생각했습니다.

    private bool isSkillMoving;
    //현제 스킬에 의해서 움직이고 있는지 확인하는 bool값 => actionState에 있는걸로 확인하면 되는거 아닌가? 라고 생각할수도있다.
    //actionState에 bool값은 PlayerMovement를 관리하기위한 bool값이므로 다른 의미를 갖고있다.
    //자동차를 조정하겠다는 bool != 자동차가 운행중인 bool 이런것처럼

    private float previousSpeed;
    //스킬 사용 직전의 이동 속도 저장
    //previous = 1.	이전의2.	바로 앞의 (이거는 뜻을 모를까봐 썻다.) 변수 의미 = 이전속도

    public void InitActionState(PlayerActionState state, Input input)
    {
        actionState = state;
        playerInput = input;
    }
    //Player에서 new PlayerActionState이렇게 하면서 움직임,스킬,등...을 조절하는 객체를 만들어서
    //다른 곳에서 받아야하니 PlayerMovement에서 받을수있게 메서드를 받고 전달받음
    //ref를 써야 한다고 생각을 할수있지만 ref는 깊은 복사가 되었을때 사용되는것이다.
    //PlayerActionState라는 객체를 만들었기때문에 Player에서는 PlayerActionState의 힙메모리에 있는 주소를 갖는다.
    //그래서 PlayerActionState state이렇게 매개변수를 받으면 값을 받는게 아니라 주소를 받게된다.
    //그래서 ref를 사용하지 않았다.

    private void Start()
    {
       Init();
    }
    //시작하면 플레이어 module초기화해줘야 한다.? 이전에 행동이 남아있으면 시작하면 갑자기 이상하게 움직일수있기때문이다.
    public override void Init()
    {
        base.Init();
        Speed = 5;
    }

    private void FixedUpdate()
    {
      if (playerInput != null && playerInput.IsPanelInputBlocked)
      {
            StopMove();
            return;
      }

      if(isSkillMoving)
      {
            //스킬 이동 방향 적용하기
            base.SetMoveDir(skillDirection);

            //기존 이동 기능실행
            TryMove();
            return;
      }

      if(!actionState.CanMove)
      {
            //일반 움직임이 멈췄을때는 적용하지 않기
            StopMove();
            return;
      }

      base.SetMoveDir(normalDirection);

      TryMove();
    }

    //일반 이동 입력 저장
    public override void SetMoveDir(Vector2 dir)
    {
        normalDirection = dir;
    }

    //스킬 관련 이동 시작
    public void BeginSKillMove(Vector2 direction,float speed)
    {
        if (isSkillMoving) return;
        //이미 스킬 이동 중이라면 중복 실행 방지하기 위해 if문 사용

        previousSpeed = Speed;
        //기존 이동 속도 저장 = 왜 저장하냐 움직이는 MovementModule에 있는거 쓰면되는거 아니야? => 그게 아니라 이전 속도로 다시 돌아가야 하니깐 previousSpeed에 수치 저장
        //(ex)기존속도 => 스킬 속도 => 기존속도 : 이렇게 하고 싶어서 따로 변수에 저장함

        skillDirection = direction.normalized;
        //이거는 normalized이거는 정규화 벡터를 단위벡터로 만드는 키워드입니다.
        //벡터는 크기와 방향을 가지고있습니다.우리가 사용하는건 벡터의 방향입니다.그러므로 크기가 필요하지 않음으로 벡터를 정규화 합니다.
        //그냥 쓰면 되는거 아니야? 라고 생각할수도 있지만 정규화를 하지 않으면 가져온 벡터 속도또한 영향을 주기때문에 정규화를 하는겁니다.
        //이거 이해가 안가면 제가 디코로 설명해드리겠습니다.

        Speed = speed;
        //이거 뭐야 변수 선언하지도 않았는데 어떻게있는거야? => 우리가 movementModule를 상속받지 않았습니까?
        //상속을 받으면 부모의 모든걸 구현합니다. = 이거 모르면 안됨
        //그래서 걍 쉽게 생각하면 상속받아서 쓸수있다고 생각하시면 됩니다.

        isSkillMoving = true;
        //스킬 이동 활성화
        //이거 스킬실행되었다는거 표현하기위해서 이렇게함
    }

    public void EndSKillMove()
    //스킬 사용이 끝났으면 vector.zero할당하기 스킬로 움직이는거 멈추게 하기
    {
        if (!isSkillMoving) return;
        //스킬 사용중이 아니면 실행하지 않음 = 스킬도 사용안하는데 실행되면 오류생길수있기때문입니다.

        isSkillMoving = false;
        //기존에 움직이는거 실행하지 않으려고 변수이렇게 값을 바꿈

        Speed = previousSpeed;
        //우리가 기존에 속도에 저장하는거 그거 다시 할당하기

        StopMove();
        //실제 이동 정지하기
    }
}
