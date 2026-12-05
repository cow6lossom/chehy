using System;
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

    public Input InputCompo {  get; private set; }

    public PlayerMovment MoveCompo { get; private set; }

    public PlayerAttack AttackCompo { get; private set; }

    public PlayerSkill SkillCompp { get; private set; }

    public Animator animator;

    private void Awake()
    {
        ActionState = new PlayerActionState();
        //플레이어의 움직임을 조작할수있는 객체를 만들기

        animator = GetComponent<Animator>();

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
        InputCompo.OnSkillUsed += SkillCompp.UseSkill;

        //상호작용 관련 구독
        //InputCompo.OnlnteractPressed += SkillCompp.InteractPressed;

        //주머니에 넣기 구독
        //InputCompo.OnBagToggled += SkillCompp.BagToggled;

        //아이템 사용하기 구독
        //InputCompo.OnItemUsed += SkillCompp.ItemUsed;

        //아이템 버리기 구독
        //InputCompo.OnItemThrow += SkillCompp.ItemThrow;
    }

    private void Update()
    {
        SetMoveAnimation(InputCompo.Dir,InputCompo.LastDir);
        AttackCompo.transform.rotation = Quaternion.Euler(0, 0, InputCompo.mouseAngle);
    }

    public override void GetDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            health = 0;
            Destroy(gameObject);
        }
    }

    public void SetMoveAnimation(Vector2 direction,Vector2 lasdirection)
    {
        bool isMoving = direction.sqrMagnitude > 0.01f;

        animator.SetBool("IsMoving", isMoving);

        if (!isMoving) return;

        animator.SetFloat("MoveX", lasdirection.x);
        animator.SetFloat("MoveY", lasdirection.y);
    }


    private void OnDisable()
    {
        InputCompo.OnMoved -= MoveCompo.SetMoveDir;

        InputCompo.OnAttacked -= AttackCompo.Attack;

        //PlayerDeadCountManger.instance.Count();
    }
}
