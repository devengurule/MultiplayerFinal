using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : NetworkBehaviour
{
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
        StartGame.SetActive(false);
        RoomCode.SetActive(false);
        ReadyUnready.SetActive(false);

        ConnectionManager.OnSessionCodeGenerated += UpdateRoomCode;
        LobbyManager.ReadyChanged += UpdatedIsReady;
        LobbyManager.AllReadyChanged += UpdateStartGame;
    }

    private void OnDisable()
    {
        ConnectionManager.OnSessionCodeGenerated -= UpdateRoomCode;
        LobbyManager.ReadyChanged -= UpdatedIsReady;
        LobbyManager.AllReadyChanged -= UpdateStartGame;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsHost)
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

        StartGame.SetActive(true);
        RoomCode.SetActive(true);
        StartGameGrey.SetActive(false);
        ReadyUnready.SetActive(false);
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
            Debug.Log("All is ready");

            StartGameGrey.SetActive(false);
            StartGame.GetComponent<Button>().enabled = true;
        }
        else
        {
            Debug.Log("Not all is ready");

            StartGameGrey.SetActive(true);
            StartGame.GetComponent<Button>().enabled = false;
        }
    }

    public void ToggleReady()
    {
        GameManager.instance.lobbyManager.ToggleIsReady();
    }
}
