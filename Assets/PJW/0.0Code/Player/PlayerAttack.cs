
using System.Runtime.InteropServices.WindowsRuntime;
using Tyu.Modules;
using Tyu.Scripts.Results;
using Tyu.Scripts.SO;
using UnityEngine;

public class PlayerAttack : AttackModule
{
    //일반 공격에 사용하는 공격 설정SO 직력화해서 받아오기
    [SerializeField]private AttackSettingSO _attackSettingSO;

    //일반 공격 실행
    public void Attack()
    {
        //기존 공격 기능 재사용하기 AttackModule에서 상속받은거 사용하기
        TryAttack(_attackSettingSO);    
    }

    public void SkillAttack(AttackSettingSO setting)
    {
        //공격할 데이터가 없다면 실행하지 않기
        if (setting == _attackSettingSO) return;
        
        //스킬에서 전달받은 공격 설정으로 공격 (받은 setting이라는 변수로)
        TryAttack(setting);
    }
}
