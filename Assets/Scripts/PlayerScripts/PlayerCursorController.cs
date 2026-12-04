using Unity.Netcode;
using UnityEngine;

public class PlayerCursorController : NetworkBehaviour
{
    [SerializeField] private GameObject crosshairPrefab;
    private GameObject crosshair;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner || crosshairPrefab == null) { return; }

        MouseHoverCheck.IsHovering += UIHovering;

        crosshair = Instantiate(crosshairPrefab);

        Cursor.visible = false;
    }

    public override void OnNetworkDespawn()
    {
        MouseHoverCheck.IsHovering -= UIHovering;

        if (crosshair != null) 
        {
            Destroy(crosshair);
            crosshair = null;
        }
    }

    private void UIHovering(bool isHovering)
    {
        Cursor.visible = isHovering;

        crosshair.GetComponent<SpriteRenderer>().enabled = !isHovering;
    }
}
