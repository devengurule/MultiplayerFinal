using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCursorController : NetworkBehaviour
{
    [SerializeField] private GameObject crosshairPrefab;
    private GameObject crosshair;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsOwner || crosshairPrefab == null) { return; }

        GameObject crosshair = Instantiate(crosshairPrefab);
        Debug.Log("Crosshair Spawned");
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
