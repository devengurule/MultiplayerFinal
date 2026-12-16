using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class LobbyManager : NetworkBehaviour
{
    public NetworkList<PlayerData> Players;
    public static event Action<LobbyManager> Spawned;
    public static event Action PlayersListChanged;
    public static event Action<bool> ReadyChanged;
    public static event Action<bool> AllReadyChanged;
    private bool isReady;

    private void Awake()
    {
        Players = new NetworkList<PlayerData>();
    }

    public override void OnNetworkSpawn()
    {
        Players.OnListChanged += _ => PlayersListChanged?.Invoke();

        Spawned?.Invoke(this);
        // Only the server needs to know when players connect and disconnect
        // This prevents clients from creating their own list of connected players
        if (IsServer)
        {
            // Is called anytime a player connects
            NetworkManager.Singleton.OnClientConnectedCallback += PlayerConnected;
            // Is called anytime a player disconnects
            NetworkManager.Singleton.OnClientDisconnectCallback += PlayerDisconnected;

            // Register players incase callbacks happen before we are subscribed
            foreach (ulong id in NetworkManager.Singleton.ConnectedClientsIds)
            {
                PlayerConnected(id);
            }

            // Set ready up for host to true
            SetReadyUpRpc(true);

            CheckAllReadyRpc();
        }

        if (IsClient)
        {
            SetUsernameRpc(new FixedString64Bytes(GameManager.instance.GetInputUsername()));
        }
    }

    public override void OnNetworkDespawn()
    {
        Players.OnListChanged -= _ => PlayersListChanged?.Invoke();

        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= PlayerConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= PlayerDisconnected;
        }
    }

    private void PlayerConnected(ulong id)
    {
        // Check for an existing entry to prevent duplicates
        foreach (PlayerData player in Players)
        {
            if (player.ClientId == id) return;
        }

        // Add player to players list
        PlayerData newPlayer = new PlayerData
        {
            ClientId = id,
            Username = new FixedString64Bytes($"Player [{id}]"),
            PlayerColor = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f),
            isReady = false
        };

        Players.Add(newPlayer);

        CheckAllReadyRpc();
    }

    private void PlayerDisconnected(ulong id)
    {
        // Deletes client from players list
        // Loop backwards to catch all possible entries without shifting the list
        for (int i = Players.Count - 1; i >= 0; i--)
        {
            if (Players[i].ClientId == id) Players.RemoveAt(i);
        }
    }

    public PlayerData GetPlayerWithID(ulong id)
    {
        foreach (PlayerData player in Players)
        {
            if (player.ClientId == id) return player;
        }

        // Return junk player data is no good player exists
        return new PlayerData
        {
            ClientId = ulong.MaxValue,
            Username = new FixedString64Bytes(""),
            PlayerColor = Color.white,
            isReady = false
        };
    }

    public void ToggleIsReady()
    {
        isReady = !isReady;
        ReadyChanged?.Invoke(isReady);

        SetReadyUpRpc(isReady);
    }

    [Rpc(SendTo.Server)]
    private void SetUsernameRpc(FixedString64Bytes username, RpcParams rpcParams = default)
    {
        ulong id = rpcParams.Receive.SenderClientId;

        PlayerConnected(id);

        for (int i = 0; i < Players.Count; i++)
        {
            if (Players[i].ClientId == id)
            {
                PlayerData data = Players[i];

                data.Username = username == "" ? Players[i].Username : username;

                Players[i] = data;

                return;
            }
        }
    }

    [Rpc(SendTo.Server)]
    private void SetReadyUpRpc(bool ready, RpcParams rpcParams = default)
    {
        ulong id = rpcParams.Receive.SenderClientId;

        PlayerConnected(id);

        for (int i = 0; i < Players.Count; i++)
        {
            if (Players[i].ClientId == id)
            {
                PlayerData data = Players[i];

                data.isReady = ready;

                Players[i] = data;

                break;
            }
        }
        CheckAllReadyRpc();
    }

    [Rpc(SendTo.Server)]
    private void CheckAllReadyRpc(RpcParams rpcParams = default)
    {
        if (Players.Count > 1)
        {
            foreach (PlayerData player in Players)
            {
                if (!player.isReady && player.ClientId != OwnerClientId)
                {
                    AllReadyChanged?.Invoke(false);
                    return;
                }
            }

            AllReadyChanged?.Invoke(true);
        }
        else
        {
            AllReadyChanged?.Invoke(false);
        }
    }

    [Rpc(SendTo.Server)]
    public void PlayerDiedRpc(RpcParams rpcParams = default)
    {
        ulong id = rpcParams.Receive.SenderClientId;

        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(id, out var client))
        {
            NetworkObject player = client.PlayerObject;

            if (player != null && player.IsSpawned)
            {
                player.Despawn(false);
                Destroy(player.gameObject);

                GameLostRpc(id);
            }
        }

        CheckForWinner();
    }
    private void CheckForWinner()
    {
        if (!IsServer) return;

        int aliveCount = 0;
        ulong winnerId = ulong.MaxValue;

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.PlayerObject != null && client.PlayerObject.IsSpawned)
            {
                aliveCount++;
                winnerId = client.ClientId;
            }
        }

        if (aliveCount == 1)
        {
            GameWonRpc(winnerId);
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void GameWonRpc(ulong winnerId)
    {
        if (NetworkManager.Singleton.LocalClientId != winnerId) return;

        GetComponent<AudioSource>().PlayOneShot(GameManager.instance.sfxController.GetAudioClip(SFX.victory));

        GameManager.instance.WinGame();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void GameLostRpc(ulong loserId)
    {
        if (NetworkManager.Singleton.LocalClientId != loserId) return;

        GetComponent<AudioSource>().PlayOneShot(GameManager.instance.sfxController.GetAudioClip(SFX.failure));
    }
}
