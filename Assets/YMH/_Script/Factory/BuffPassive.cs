internal class BuffPassive : PassiveBase
{
    public BuffPassive(PassiveData data) : base(data)
    {
    }

    public override void Apply()
    {
        PassiveEvents.RaisePassiveEquipped(this);
    }

    public override void Remove()
    {
        PassiveEvents.RaisePassiveUnequipped(this);
    }
}