using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSkill : MonoBehaviour
{
    [SerializeField] private float dashSpeed = 8;//대시거리
    [SerializeField] private SkillDataList skillDataList;
    private SkillDataSO currentSkillData;

    private int count = 0;

    private PlayerMovment moveCompo;

    private PlayerAttack attackCompo;
    public void Init(PlayerMovment moveCom,PlayerAttack attackCom)
    {
        moveCompo = moveCom;
        attackCompo = attackCom;
    }

    public void Dash()
    //오르쪽클릭
    {
        StartCoroutine(DashCooltime());
        if(count < 2)
        {
            StartCoroutine(DashUse());
        }
    }
    #region"Dash"
    public IEnumerator DashUse()
    {
        moveCompo.Speed = dashSpeed;
        yield return new WaitForSeconds(2f);
        moveCompo.Speed = 1f;
        count++;
    }   

    public IEnumerator DashCooltime()
    {
        yield return new WaitForSeconds(2f);
        count = 0;
        Debug.Log("대시 초기화");
    }
    #endregion


    public void Skill()
    //Q클릭
    {
        Debug.Log("스킬");
        if (currentSkillData.itemType == ItemType.AttackType)
        {
            Debug.Log("현제 공격스킬");
        }
        if (currentSkillData.itemType == ItemType.HeelType)
        {

        }
    }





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
}
