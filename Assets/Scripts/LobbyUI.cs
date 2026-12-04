using TMPro;
using Unity.Netcode;
using UnityEngine;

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
    }

    private void OnDisable()
    {
        ConnectionManager.OnSessionCodeGenerated -= UpdateRoomCode;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsHost)
        {
            StartGame.SetActive(false);
            RoomCode.SetActive(false);
            ReadyUnready.SetActive(true);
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
}
