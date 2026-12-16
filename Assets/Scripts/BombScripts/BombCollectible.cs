using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BombCollectible : MonoBehaviour
{
    [SerializeField] private Dictionary<BombSO, int> bombList = new Dictionary<BombSO, int>();

    public BombSO GetBomb()
    {
        if (bombList.Count <= 0) return null;

        int totalWeight = 0;

        foreach (int itemWeight in bombList.Values)
        {
            totalWeight += itemWeight;
        }

        int randomRoll = Random.Range(0, totalWeight + 1);

        foreach (var item in  bombList)
        {
            randomRoll -= item.Value;

            if (randomRoll <= 0) return item.Key;
        }

        return null;
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
