using System;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }
    public event Action JoinedRoom;
    public event Action GameEnd;
    [SerializeField] private GameObject playerPrefab;
    private string roomCode;
    private string playerUsername;
    private ConnectionManager session;
    public LobbyManager lobbyManager { get; private set; }
    public SFXController sfxController { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        instance = this;
    }

    private void Start()
    {
        sfxController = GetComponent<SFXController>();

        session = GetComponent<ConnectionManager>();

        session.OnSessionJoined += EnterRoom;
        session.OnSessionLeft += SessionLeft;

        LobbyManager.Spawned += OnLobbySpawned;

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;

        HPController.OnDead += PlayerDeath;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;

        if (session != null)
        {
            session.OnSessionJoined -= EnterRoom;
            session.OnSessionLeft -= SessionLeft;
        }

        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }

        if (lobbyManager != null)
        {
            LobbyManager.Spawned -= OnLobbySpawned;
        }

        HPController.OnDead -= PlayerDeath;
    }

    #region Network Things
    public async void Host()
    {
        try
        {
            SceneManager.LoadScene("LobbyScene", LoadSceneMode.Single);

            await session.HostSession();
        }
        catch
        {
            Debug.Log("[GAMEMANAGER] Failed to host session");
        }
    }

    public async void Join()
    {
        try
        {
            await session.JoinSession(roomCode);
        }
        catch
        {
            Debug.Log("[GAMEMANAGER] Failed to join session");
        }
    }

    public async void Leave()
    {
        Debug.Log("Leaving Game...");
        try
        {
            await session.LeaveSession();
        }
        catch (Exception ex)
        {
            Debug.Log($"[GAMEMANAGER] Failed to leave session: {ex}");
        }
    }

    private void EnterRoom()
    {
        JoinedRoom?.Invoke();
    }

    private void SessionLeft()
    {
        Cursor.visible = true;
        SceneManager.LoadScene("MainScene");
    }

    private void OnClientConnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        SpawnPlayer(clientId);
    }

    private void OnClientDisconnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        DespawnPlayer(clientId);
    }

    private void SpawnPlayer(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        
        GameObject player = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);

        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);
    }

    private void DespawnPlayer(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        Debug.Log($"Client {clientId} disconnected.");
    }
    #endregion

    private void PlayerDeath()
    {
        GameObject[] alivePlayers = GameObject.FindGameObjectsWithTag("Player");

        if (alivePlayers.Length == 1)
        {
            GameEnd?.Invoke();
        }
    }

    public string GetInputUsername()
    {
        return playerUsername;
    }

    public void OnLobbySpawned(LobbyManager lm)
    {
        if (lobbyManager == null)
        {
            lobbyManager = lm;
        }
    }

    public void UpdateCodeValue(string val)
    {
        roomCode = val;
    }

    public void UpdateUsernameValue(string val)
    {
        playerUsername = val;
    }

    public void StartGame()
    {
        NetworkManager.Singleton.SceneManager.LoadScene("GameField", LoadSceneMode.Single);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void WinGame()
    {
        GameEnd?.Invoke();
    }
}
