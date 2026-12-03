namespace Tyu.Scripts.Boss.FSM
{
    public enum StateEnum
    {
        
        Idle,
        Chase,
        Phase2,
        DealTime,

        #region RedBeanMouse

        SleeveAttack,
        Stab,
        Lotus1,
        Lotus2,
        FlowerHairpin,
        HairpinShoot,
        #endregion
        
        #region WantedLeg
        Intro,
        Charge,
        Curse,
        ArmSwing, 
        Roar,
        Crying
        #endregion
    }
}