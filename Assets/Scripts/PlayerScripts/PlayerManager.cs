using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PlayerManager : NetworkBehaviour
{
    [SerializeField] private TMP_Text username;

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
    }

    public void SetUsername(string newUsername)
    {
        username.text = newUsername;
    }

    public void SetColor(Color newColor)
    {
        GetComponent<SpriteRenderer>().color = newColor;
    }
}
