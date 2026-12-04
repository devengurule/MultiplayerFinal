using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PlayerManager : NetworkBehaviour
{
    [SerializeField] private TMP_Text username;
    [SerializeField] private Color readyColor;
    [SerializeField] private Color unreadyColor;

    public override void OnNetworkSpawn()
    {
        LobbyManager.PlayersListChanged += SetCharacteristics;

        SetCharacteristics();

        if (!IsOwner) return;

        SetCameraTarget(gameObject);
    }

    public override void OnNetworkDespawn()
    {
        LobbyManager.PlayersListChanged -= SetCharacteristics;
    }

    private void SetCameraTarget(GameObject target)
    {
        if (Camera.main.gameObject.GetComponent<FollowTarget>() != null)
        {
            Camera.main.gameObject.GetComponent<FollowTarget>().SetTarget(target);
        }
    }

    private void SetCharacteristics()
    {
        PlayerData data = GameManager.instance.lobbyManager.GetPlayerWithID(OwnerClientId);

        SetUsername(data.Username.ToString());
        SetColor(data.PlayerColor);
        SetReady(data.isReady);
    }

    private void SetUsername(string newUsername)
    {
        username.text = newUsername;
    }

    private void SetColor(Color newColor)
    {
        GetComponent<SpriteRenderer>().color = newColor;
    }

    private void SetReady(bool ready)
    {
        username.color = ready ? readyColor : unreadyColor;
    }
}
