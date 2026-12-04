using Unity.Netcode;
using UnityEngine;

public class PlayerCursorController : NetworkBehaviour
{
    [SerializeField] private GameObject crosshairPrefab;
    private GameObject crosshair;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner || crosshairPrefab == null) { return; }

        GameObject crosshair = Instantiate(crosshairPrefab);

        Cursor.visible = false;
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();

        if (crosshair != null) 
        {
            Destroy(crosshair);
            crosshair = null;
        }
    }
}
