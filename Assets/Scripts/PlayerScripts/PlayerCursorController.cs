using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCursorController : NetworkBehaviour
{
    [SerializeField] private GameObject crosshairPrefab;
    private GameObject crosshair;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner || crosshairPrefab == null) { return; }

        MouseHoverCheck.IsHovering += UIHovering;
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += AllClientsFinishedLoading;


        crosshair = Instantiate(crosshairPrefab);

        Cursor.visible = false;
    }

    public override void OnNetworkDespawn()
    {
        MouseHoverCheck.IsHovering -= UIHovering;
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= AllClientsFinishedLoading;


        if (crosshair != null) 
        {
            Destroy(crosshair);
            crosshair = null;
        }
    }

    private void AllClientsFinishedLoading(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        RespawnCrosshair();
    }

    private void RespawnCrosshair()
    {
        if (crosshair != null) Destroy(crosshair);

        crosshair = Instantiate(crosshairPrefab);

        Cursor.visible = false;
    }

    private void UIHovering(bool isHovering)
    {
        if (crosshair == null) return;

        Cursor.visible = isHovering;

        crosshair.GetComponent<SpriteRenderer>().enabled = !isHovering;
    }
}
