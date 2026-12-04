using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private TMP_InputField roomCodeInput;
    [SerializeField] private TMP_InputField usernameInput;
    private string roomCode => roomCodeInput.text;
    private string playerUsername => usernameInput.text;
    private ConnectionManager session;
    public LobbyManager lobbyManager { get; private set; }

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
        session = ConnectionManager.instance;

        session.OnSessionJoined += EnterRoom;
        session.OnSessionLeft += SessionLeft;

        LobbyManager.Spawned += OnLobbySpawned;

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
    }

    private void Update()
    {
        //Debug.Log(lobbyManager == null);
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
    }

    public async void Host()
    {
        Debug.Log("Making Game...");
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
        Debug.Log("Joining Game...");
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
        catch
        {
            Debug.Log("[GAMEMANAGER] Failed to leave session");
        }
    }

    private void EnterRoom()
    {
        Debug.Log("Entered Room");
    }

    private void SessionLeft()
    {
        Debug.Log("Leaving");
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

        Debug.Log("GameManager: " + Time.time);

        GameObject player = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);

        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);
    }

    private void DespawnPlayer(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        Debug.Log($"Client {clientId} disconnected.");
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

    public void Quit()
    {
        Application.Quit();
    }
}
