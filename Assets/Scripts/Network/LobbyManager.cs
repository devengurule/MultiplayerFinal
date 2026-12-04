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
        Debug.Log("Lobby: " + Time.time);
        // Add player to players list
        PlayerData newPlayer = new PlayerData
        {
            ClientId = id,
            Username = new FixedString64Bytes($"Player [{id}]"),
            PlayerColor = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f)
        };

        Players.Add(newPlayer);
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
            PlayerColor = Color.white
        };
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
}
