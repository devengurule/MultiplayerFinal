using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HPController : NetworkBehaviour
{
    [SerializeField] private int MaxHp;
    public static event Action<int> InitalizeHP;
    public static event Action<int> HPChanged;
    public static event Action OnDead;
    private int hp;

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

        GetComponent<AudioSource>().PlayOneShot(GameManager.instance.sfxController.GetAudioClip(SFX.hurt));

        hp -= amount;

        if (hp <= 0)
        {
            OnDead?.Invoke();

            GetComponent<AudioSource>().PlayOneShot(GameManager.instance.sfxController.GetAudioClip(SFX.failure));

            GameManager.instance.lobbyManager.PlayerDiedRpc();

            return;
        }

        HPChanged?.Invoke(hp);
    }

    [Rpc(SendTo.Owner)]
    public void HealRpc(int amount)
    {
        hp += amount;
        HPChanged?.Invoke(hp);
    }
}