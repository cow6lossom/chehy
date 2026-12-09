using System;
using UnityEngine;

public class BossAnimation :  MonoBehaviour
{
    private Animator _aniCompo;

    public event Action OnOneSkillAttack;

    [Header("Hash")] [SerializeField] private int _idleHash = Animator.StringToHash("IDLE");
    [SerializeField] private int _enterHash = Animator.StringToHash("ENTER");
    [SerializeField] private int _outHash = Animator.StringToHash("OUT");
    [SerializeField] private int _oneSkillHash = Animator.StringToHash("ONESKILL");
    [SerializeField] private int _twoSkillHash = Animator.StringToHash("TWOSKILL");
    [SerializeField] private int _threeSkillHash = Animator.StringToHash("THREESKILL");
    [SerializeField] private int _fourSkillHash = Animator.StringToHash("FOURSKILL");

    private void Awake()
    {
        _aniCompo = GetComponent<Animator>();
    }

    public void Flip(Transform target, bool flip)
    {
        if(flip) 
            target.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else
            target.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    public void Idle()
    {
        Cancel();
        _aniCompo.SetBool(_idleHash, true);
    }

    public void Enter()
    {
        Cancel();
        _aniCompo.SetBool(_enterHash, true);
    }

    public void Out()
    {
        Cancel();
        _aniCompo.SetTrigger(_outHash);
    }

    public void OneSkill()
    {
        Cancel();
        _aniCompo.SetTrigger(_oneSkillHash);
    }

    // Boots_resentmentAttack 클립의 Animation Event에서 호출된다.
    public void OneSkillAttackEvent()
    {
        OnOneSkillAttack?.Invoke();
    }

    public void TwoSkill()
    {
        Cancel();
        _aniCompo.SetBool(_twoSkillHash, true);
    }

    public void ThreeSkill()
    {
        Cancel();
        _aniCompo.SetBool(_threeSkillHash, true);
    }

    public void FourSkill()
    {
        Cancel();
        _aniCompo.SetBool(_fourSkillHash, true);
    }

    public void Cancel()
    {
        _aniCompo.SetBool(_idleHash, false);
        _aniCompo.SetBool(_enterHash, false);
        _aniCompo.ResetTrigger(_outHash);
        _aniCompo.ResetTrigger(_oneSkillHash);
        _aniCompo.SetBool(_twoSkillHash, false);
        _aniCompo.SetBool(_threeSkillHash, false);
        _aniCompo.SetBool(_fourSkillHash, false);
    }
}
