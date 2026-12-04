using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : NetworkBehaviour
{
    [SerializeField] private GameObject LoadingScreen;

    [Header("Host Stuff")]
    [SerializeField] private GameObject StartGame;
    [SerializeField] private GameObject StartGameGrey;
    [SerializeField] private GameObject RoomCode;
    [SerializeField] private TMP_Text RoomCodeText;

    [Header("Client Stuff")]
    [SerializeField] private GameObject ReadyUnready;
    [SerializeField] private GameObject ReadyText;
    [SerializeField] private GameObject UnreadyText;
    [SerializeField] private GameObject ReadyUnreadyGreen;

    private void OnEnable()
    {
        LoadingScreen.SetActive(true);

        ConnectionManager.OnSessionCodeGenerated += UpdateRoomCode;
        GameManager.instance.JoinedRoom += EnteredLobby;
        LobbyManager.ReadyChanged += UpdatedIsReady;
        LobbyManager.AllReadyChanged += UpdateStartGame;
    }

    private void OnDisable()
    {
        if (GameManager.instance != null)
        {
            ConnectionManager.OnSessionCodeGenerated -= UpdateRoomCode;
            GameManager.instance.JoinedRoom -= EnteredLobby;
        }

        LobbyManager.ReadyChanged -= UpdatedIsReady;
        LobbyManager.AllReadyChanged -= UpdateStartGame;
    }

    private void EnteredLobby()
    {
        LoadingScreen.SetActive(false);

        if (IsHost)
        {
            StartGame.SetActive(true);
            RoomCode.SetActive(true);
            StartGameGrey.SetActive(true);
            ReadyUnready.SetActive(false);
        }
        else
        {
            StartGame.SetActive(false);
            RoomCode.SetActive(false);
            ReadyUnready.SetActive(true);
            ReadyText.SetActive(true);
            UnreadyText.SetActive(false);
            ReadyUnreadyGreen.SetActive(false);
        }
    }

    private void UpdateRoomCode(string code)
    {
        RoomCodeText.text = code;
    }

    private void UpdatedIsReady(bool ready)
    {
        if (ready)
        {
            ReadyText.SetActive(false);
            UnreadyText.SetActive(true);
            ReadyUnreadyGreen.SetActive(true);
        }
        else
        {
            ReadyText.SetActive(true);
            UnreadyText.SetActive(false);
            ReadyUnreadyGreen.SetActive(false);
        }
    }

    private void UpdateStartGame(bool ready)
    {
        if (ready)
        {
            StartGameGrey.SetActive(false);
            StartGame.GetComponent<Button>().enabled = true;
        }
        else
        {
            StartGameGrey.SetActive(true);
            StartGame.GetComponent<Button>().enabled = false;
        }
    }

    public void ToggleReady()
    {
        GameManager.instance.lobbyManager.ToggleIsReady();
    }

    public void LeaveGame()
    {
        GameManager.instance.Leave();
    }
    
    public void StartGameOfficial()
    {
        LoadingScreen.SetActive(true);
        GameManager.instance.StartGame();
    }
}
