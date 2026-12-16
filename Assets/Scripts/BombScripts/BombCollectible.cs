using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class BombCollectible : NetworkBehaviour
{
    [SerializeField] private Dictionary<BombSO, int> bombList = new Dictionary<BombSO, int>();

    public static event Action CollectibleCollected;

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
        DestroySelfRpc();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void DestroySelfRpc()
    {
        if (NetworkObject != null && NetworkObject.IsSpawned)
        {
            CollectibleCollected?.Invoke();
            NetworkObject.Despawn(false);
            Destroy(gameObject);
        }
    }
}
