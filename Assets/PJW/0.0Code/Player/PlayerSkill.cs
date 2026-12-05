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
    private int count = 0;
    private float dashSpeed = 10;

    private PlayerMovment moveCompo;

    private PlayerAttack attackCompo;

    private bool isPlayingSkill = false;

    private bool canUsed = false;

    [SerializeField] private GameObject bullet;

    public void Init(PlayerMovment moveCom, PlayerAttack attackCom)
    {
        moveCompo = moveCom;
        attackCompo = attackCom;
        currentskill = Skill.A1;
    }

    public void Dash()
    //오르쪽클릭
    {
        StartCoroutine(DashCooltime());
        if (count < 2)
        {
            StartCoroutine(DashUse());
        }
    }
    #region"Dash"
    public IEnumerator DashUse()
    {
        moveCompo.Speed = dashSpeed;
        for (int i = 0; i < 10; i++)
        {
            moveCompo.Speed += 1;
        }

        yield return new WaitForSeconds(2f);
        moveCompo.Speed = 5f;
        count++;
    }   

    public IEnumerator DashCooltime()
    {
        yield return new WaitForSeconds(2f);
        count = 0;
        Debug.Log("대시 초기화");
    }
    #endregion



    public void UseSkill()
    //Q클릭
    {
        if (isPlayingSkill) return;

        isPlayingSkill = true;
        PassiveEvents.RaiseSkillUsed();

        switch (currentskill)
        {
            case Skill.A1:
                Debug.Log("찌르기 스킬");
                SkillOne();
                break;

            case Skill.A2:
                Debug.Log("비녀 투척");
                SkillSecound();
                break;

            case Skill.A3:
                Debug.Log("쥐불놀이");
                SkillTread();
                break;

            case Skill.A4:
                Debug.Log("패각");
                SkillTread();
                break;

            case Skill.A5:
                Debug.Log("달인 인삼");
                SkillFour();
                break;
        }
    }


    public void SkillChange(Skill skill)
    {
        currentskill = skill;
    }

    public void SkillOne()
    {
        StartCoroutine(SkillOneCortine());
    }

    IEnumerator SkillOneCortine()
    {
        moveCompo.StopMove();

        attackCompo.Attack(true);

        //적 피격확인
        yield return new WaitForSeconds(5f);

        //피격확인 =>
        //UI변경


        yield return new WaitForSeconds(2f);
    }



    public void SkillSecound()
    {

    }

    IEnumerator SkillSecondCortine()
    {
        yield return new WaitForSeconds(5f);
        if (canUsed)
            Instantiate(bullet);
    }

    public void SkillTread()
    {

    }

    public void SkillFour()
    {

    }

    public void SkillFive()
    {

    }




    #region"잡것들"
        public void InteractPressed()
        //F
        {
            Debug.Log("상호작용");
        }

        public void BagToggled()
        //R
        {
            Debug.Log("주머니");
        }

        public void ItemUsed()
        //E
        {
            Debug.Log("아이템 사용");
        }

        public void ItemThrow()
        //B
        {
            Debug.Log("아이템 버리기");
        }
    #endregion
}
