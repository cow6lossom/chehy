using System;
using Tyu.Scripts;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Tyu.Modules;
using Tyu.Scripts.SO;

public class Player : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 100f;

    public Input InputCompo {  get; private set; }

    public PlayerMovment MoveCompo { get; private set; }

    public PlayerAttack AttackCompo { get; private set; }

    public PlayerSkill SkillCompp { get; private set; }


    private void Awake()
    {
        InputCompo = GetComponentInChildren<Input>();

        MoveCompo = GetComponentInChildren<PlayerMovment>();

        AttackCompo = GetComponentInChildren<PlayerAttack>();

        SkillCompp = GetComponentInChildren<PlayerSkill>();

        SkillCompp.Init(MoveCompo, AttackCompo);
    }


    private void Start()
    {
        InputCompo.OnMoved += MoveCompo.SetMoveDir;

        InputCompo.OnAttacked += AttackCompo.Attack;

        //대시 관련 구독
        InputCompo.Dashed += SkillCompp.Dash;

        //스킬 관련 구독
        InputCompo.OnSkillUsed += SkillCompp.Skill;

        //상호작용 관련 구독
        InputCompo.OnlnteractPressed += SkillCompp.InteractPressed;

        //주머니에 넣기 구독
        InputCompo.OnBagToggled += SkillCompp.BagToggled;

        //아이템 사용하기 구독
        InputCompo.OnItemUsed += SkillCompp.ItemUsed;

        //아이템 버리기 구독
        InputCompo.OnItemThrow += SkillCompp.ItemThrow;
    }

    public void GetDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            health = 0;
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        InputCompo.OnMoved -= MoveCompo.SetMoveDir;

        InputCompo.OnAttacked -= AttackCompo.Attack;
    }
}
