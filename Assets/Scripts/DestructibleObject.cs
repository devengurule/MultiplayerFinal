using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DestructibleObject : NetworkBehaviour
{
    [SerializeField] private int MaxHp;
    public event Action<int> InitalizeHP;
    public event Action<int> HPChanged;
    public event Action OnDead;
    private int hp;
    [SerializeField] private GameObject cracksA;
    [SerializeField] private GameObject cracksB;
    [SerializeField] private GameObject cracksC;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        hp = MaxHp;

        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += AllClientsFinishedLoading;
    }

    public override void OnNetworkDespawn()
    {
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= AllClientsFinishedLoading;
    }

    private void AllClientsFinishedLoading(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (!IsOwner) return;

        hp = MaxHp;

        InitalizeHP?.Invoke(hp);
    }

    [Rpc(SendTo.Owner)]
    public void TakeDamageRpc(int amount)
    {
        if (SceneManager.GetActiveScene().name == "LobbyScene") return;

        hp -= amount;

        if (hp <= 0)
        {
            OnDead?.Invoke();

            NetworkObject.Despawn(false);
            Destroy(gameObject);

            return;
        }

        UpdateCracksRPC((byte)hp);
        HPChanged?.Invoke(hp);
    }

    [Rpc(SendTo.Owner)]
    public void HealRpc(int amount)
    {
        hp += amount;
        HPChanged?.Invoke(hp);
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void UpdateCracksRPC(byte hp)
    {
        if (hp <= 1)
        {
            cracksA.SetActive(true);
            cracksB.SetActive(true);
            cracksC.SetActive(true);
        }
        else if (hp <= 2)
        {
            cracksA.SetActive(true);
            cracksB.SetActive(true);
        }
        else if (hp <= 3)
        {
            cracksA.SetActive(true);
        }
    }
}
