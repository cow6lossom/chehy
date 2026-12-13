
using System.Collections.Generic;
using UnityEngine;

public class PassiveManager : MonoBehaviour
{
    private readonly List<PassiveBase> _ownedPassives = new List<PassiveBase>();
    private readonly List<PassiveBase> _equippedPassives = new List<PassiveBase>();

    public const int MaxOwnedCount = 8;
    public const int MaxEquippedCount = 3;

    public bool HasFreeSlot => _ownedPassives.Count < MaxOwnedCount;
    public IReadOnlyList<PassiveBase> OwnedPassives => _ownedPassives;
    public IReadOnlyList<PassiveBase> EquippedPassives => _equippedPassives;

    public List<PassiveBase> GetAvailablePassives(List<PassiveBase> candidates)
    {
        List<PassiveBase> available = new List<PassiveBase>();

        if (candidates == null)
            return available;

        foreach (PassiveBase passive in candidates)
        {
            if (passive == null || passive.Data == null)
                continue;

            PassiveBase owned = _ownedPassives.Find(p => p.Data.PassiveName == passive.Data.PassiveName);

            if (owned == null || owned.Level < 3)
                available.Add(passive);
        }

        return available;
    }

    public bool AddPassive(PassiveBase passive)
    {
        if (passive == null || passive.Data == null)
            return false;

        PassiveBase existing = _ownedPassives.Find(p => p.Data.PassiveName == passive.Data.PassiveName);

        if (existing != null)
        {
            if (existing.Level >= 3)
                return false;

            int targetLevel = Mathf.Min(3, Mathf.Max(existing.Level, passive.Level + 1));

            if (targetLevel == existing.Level)
                return true;

            bool isEquipped = _equippedPassives.Contains(existing);

            if (isEquipped)
                UnequipPassive(existing);

            while (existing.Level < targetLevel)
                existing.LevelUp();

            if (isEquipped)
                EquipPassive(existing);

            return true;
        }

        if (_ownedPassives.Count >= MaxOwnedCount)
            return false;

        _ownedPassives.Add(passive);
        return true;
    }

    public bool RemovePassive(PassiveBase passive)
    {
        if (passive == null || !_ownedPassives.Contains(passive))
            return false;

        if (_equippedPassives.Contains(passive))
            UnequipPassive(passive);

        _ownedPassives.Remove(passive);
        return true;
    }

    public void EquipPassive(PassiveBase passive)
    {
        if (passive == null || _equippedPassives.Count >= MaxEquippedCount)
            return;

        if (!_ownedPassives.Contains(passive) || _equippedPassives.Contains(passive))
            return;

        _equippedPassives.Add(passive);
        passive.Apply();
    }

    public void UnequipPassive(PassiveBase passive)
    {
        if (passive == null || !_equippedPassives.Contains(passive))
            return;

        passive.Remove();
        _equippedPassives.Remove(passive);
    }

    public bool ReplaceEquippedPassive(PassiveBase current, PassiveBase next)
    {
        int index = _equippedPassives.IndexOf(current);

        if (index < 0 || next == null || !_ownedPassives.Contains(next))
            return false;

        if (_equippedPassives.Contains(next))
            return false;

        current.Remove();
        _equippedPassives[index] = next;
        next.Apply();

        return true;
    }
    
    public void ResetPassives()
    {
        for (int i = _equippedPassives.Count - 1; i >= 0; i--)
        {
            UnequipPassive(_equippedPassives[i]);
        }

        foreach (PassiveBase passive in _ownedPassives)
        {
            if (passive != null)
                passive.Level = 1;
        }

        _ownedPassives.Clear();
        _equippedPassives.Clear();
    }
}
