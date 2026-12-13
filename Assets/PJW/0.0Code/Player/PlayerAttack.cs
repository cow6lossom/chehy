
using System.Runtime.InteropServices.WindowsRuntime;
using System;
using Tyu.Modules;
using Tyu.Scripts.Results;
using Tyu.Scripts.SO;
using UnityEngine;

public class PlayerAttack : AttackModule
{
    //일반 공격에 사용하는 공격 설정SO 직력화해서 받아오기
    [SerializeField]private AttackSettingSO _attackSettingSO;

    private PlayerAnimation animationCompo;

    private int attackCount = 1;
    [SerializeField, Min(0f)] private float comboInputWindow = 2f;
    [SerializeField, Min(0f)] private float basicAttackCooldown = 0.4f;
    private float lastAttackTime = float.NegativeInfinity;

    public int NextAttackCombo => Time.time - lastAttackTime > comboInputWindow ? 1 : attackCount;
    public bool CanStartAttack => attackCount != 1 || Time.time - lastAttackTime >= basicAttackCooldown;
    public float BaseDamage => _attackSettingSO != null ? _attackSettingSO.Damage : 0f;

    public void Init(PlayerAnimation animation)
    {
        animationCompo = animation;
    }

    //일반 공격 실행
    public void Attack(Vector2 direction)
    {
        int combo = NextAttackCombo;
        animationCompo.PlayAttack(direction, combo);

        //기존 공격 기능 재사용하기 AttackModule에서 상속받은거 사용하기
        float coefficient = combo == 2 ? 0.20f : 0.15f;
        TryAttack(_attackSettingSO, BaseDamage * (1f + coefficient));

        lastAttackTime = Time.time;
        attackCount = combo == 3 ? 1 : combo + 1;
    }

    public void SkillAttack(AttackSettingSO setting)
    {
        //공격할 데이터가 없다면 실행하지 않기
        if (setting == null) return;
        
        //스킬에서 전달받은 공격 설정으로 공격 (받은 setting이라는 변수로)
        TryAttack(setting);
    }

    public bool SkillAttack(AttackSettingSO setting, float damageMultiplier)
    {
        if (setting == null) return false;

        bool didHit = false;
        TryAttack(
            setting,
            BaseDamage,
            damageMultiplier,
            _ => didHit = true);

        return didHit;
    }

    public void ResetCombo()
    {
        attackCount = 1;
        lastAttackTime = float.NegativeInfinity;
    }
}
