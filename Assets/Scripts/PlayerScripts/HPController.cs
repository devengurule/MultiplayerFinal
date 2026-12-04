using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HPController : NetworkBehaviour
{
    [SerializeField] private int MaxHp;
    public static event Action<int> HPChanged;
    private int hp;

    private void Awake()
    {
        if (!IsOwner) return;

        hp = MaxHp;
        HPChanged?.Invoke(hp);
    }

    [Rpc(SendTo.Owner)]
    public void TakeDamageRpc(int amount)
    {
        hp -= amount;
        HPChanged?.Invoke(hp);
    }

    [Rpc(SendTo.Owner)]
    public void HealRpc(int amount)
    {
        hp += amount;
        HPChanged?.Invoke(hp);
    }
}