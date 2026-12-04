using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BossProgress", menuName = "SO/BossProgress")]
public sealed class BossProgressSO : ScriptableObject
{
    [SerializeField, Min(1)] private int totalBossCount = 3;
    [NonSerialized] private HashSet<int> defeatedBossIds;

    private HashSet<int> DefeatedBossIds
    {
        get
        {
            if (defeatedBossIds == null)
                defeatedBossIds = new HashSet<int>();

            return defeatedBossIds;
        }
    }

    public int DefeatedBossCount => DefeatedBossIds.Count;

    public bool AreAllBossesDefeated =>
        DefeatedBossIds.Count >= totalBossCount;

    public bool IsBossDefeated(int bossId)
    {
        return DefeatedBossIds.Contains(bossId);
    }

    public bool MarkBossDefeated(int bossId)
    {
        return DefeatedBossIds.Add(bossId);
    }
    
    public void ResetProgress()
    {
        DefeatedBossIds.Clear();
    }
}
