using System.Collections.Generic;
using UnityEngine;

public class RewardSystem : MonoBehaviour
{
    public List<ItemData> AllItems = new List<ItemData>();
    private readonly List<ItemData> _lastOffered = new List<ItemData>();
    public List<ItemData> RollThreeRewards(System.Random rng)
    {
        List<ItemData> pool = new List<ItemData>();
        for (int i = 0; i < AllItems.Count; i++)
        {
            ItemData candidate = AllItems[i];
            if (candidate == null)
            {
                continue;
            }
            if (_lastOffered.Contains(candidate) && AllItems.Count > 3)
            {
                continue;
            }
            pool.Add(candidate);
        }
        List<ItemData> result = new List<ItemData>();
        int safety = 0;
        while (result.Count < 3 && pool.Count > 0 && safety < 30)
        {
            safety++;
            ItemData picked = PickWeighted(pool, rng);
            if (!result.Contains(picked))
            {
                result.Add(picked);
            }
        }
        _lastOffered.Clear();
        _lastOffered.AddRange(result);
        return result;
    }
    private ItemData PickWeighted(List<ItemData> pool, System.Random rng)
    {
        int totalWeight = 0;
        for (int i = 0; i < pool.Count; i++)
        {
            totalWeight += Mathf.Max(1, pool[i].Weight);
        }
        int roll = rng.Next(0, totalWeight);
        for (int i = 0; i < pool.Count; i++)
        {
            roll -= Mathf.Max(1, pool[i].Weight);
            if (roll < 0)
            {
                return pool[i];
            }
        }
        return pool[pool.Count - 1];
    }
}