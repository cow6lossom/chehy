using UnityEngine;

public class SkillContext
{
    public PlayerMovment Move { get; }

    public PlayerAttack Attack { get; }

    public Player Heatlh { get; }

    public PlayerAnimation Animation { get; }

    public PlayerActionState State { get; }

    public SkillContext(Player player)
    {
        Move = player.MoveCompo;

        Attack = player.AttackCompo;

        Heatlh = player;

        Animation = player.AnimationCompo;

        State = player.ActionState;
    }
}
