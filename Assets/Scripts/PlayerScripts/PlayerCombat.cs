using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : NetworkBehaviour
{
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private Vector2 throwForceRange;
    [SerializeField] private BombSO[] bombTypes;
    public static event Action RequestToPlaceBomb;
    public static event Action RequestToThrowBomb;
    public static event Action UseBomb;
    private Controls controls;
    private bool canCombat = true;
    private Rigidbody2D rb;
    private float maxReach = 5f;

    void Awake()
    {
        controls = new Controls();
        rb = GetComponent<Rigidbody2D>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        controls.PlayerMap.Enable();

        controls.PlayerMap.PlaceBomb.performed += RequestPlaceBomb;
        controls.PlayerMap.ThrowBomb.performed += RequestThrowBomb;

        InventoryManager.PlaceBombDecision += AttemptToPlaceBomb;
        InventoryManager.ThrowBombDecision += AttemptToThrowBomb;

        MouseHoverCheck.IsHovering += ToggleCombat;
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        controls.PlayerMap.PlaceBomb.performed -= RequestPlaceBomb;
        controls.PlayerMap.ThrowBomb.performed -= RequestThrowBomb;

        controls.PlayerMap.Disable();

        InventoryManager.PlaceBombDecision -= AttemptToPlaceBomb;
        InventoryManager.ThrowBombDecision -= AttemptToThrowBomb;

        MouseHoverCheck.IsHovering -= ToggleCombat;
    }

    private void ToggleCombat(bool isHovering)
    {
        canCombat = !isHovering;
    }

    private (Vector2 velocity, float strength) GetStrengthAndVelocity()
    {
        // (If the camera or a mouse doesn't exist, return default values.
        if (Camera.main == null || Mouse.current == null) { return (Vector2.zero, 0f); }

        // Take the current mouse position, and convert the coordinates into tangible vector.
        Vector2 mousePos = Mouse.current.position.ReadValue();

        Vector3 mouseWorldPosition3D = Camera.main.ScreenToWorldPoint(new Vector3(
            mousePos.x,
            mousePos.y,
            Camera.main.nearClipPlane
        ));

        // Lock the offset of the mouse to be in a radial shape around the player.
        Vector2 mouseWorldPos = new Vector2(mouseWorldPosition3D.x, mouseWorldPosition3D.y);
        Vector2 offset = (mouseWorldPos - (Vector2)transform.position);
        Vector2 clampedOffset = new Vector2(
        Mathf.Clamp(offset.x, -maxReach, maxReach),
        Mathf.Clamp(offset.y, -maxReach, maxReach)
    );

        // Calculate the direction through normalization, and calculate the strength by taking the magnitude.
        Vector2 direction = clampedOffset.normalized;
        float distance = clampedOffset.magnitude;

        float finalStrength = Mathf.Clamp(distance, throwForceRange.x, throwForceRange.y);

        Vector2 finalVelocity = direction * finalStrength;

        // Return the final velocity (which has the direction), and the final strength.
        return (finalVelocity, finalStrength);
    }

    private void RequestPlaceBomb(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;

        RequestToPlaceBomb?.Invoke();
    }

    private void RequestThrowBomb(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;

        RequestToThrowBomb?.Invoke();
    }

    private void AttemptToPlaceBomb(bool canPlaceBomb, BombSO selectedBomb)
    {
        if (!IsOwner) return;

        if (!canCombat || !canPlaceBomb) return;

        int bombIndex = Array.IndexOf(bombTypes, selectedBomb);
        if (bombIndex == -1) return;

        GetComponent<AudioSource>().PlayOneShot(GameManager.instance.sfxController.GetAudioClip(SFX.placeBomb));

        PlaceBombServerRpc(bombIndex);
    }

    private void AttemptToThrowBomb(bool canThrowBomb, BombSO selectedBomb)
    {
        if (!IsOwner) return;

        if (!canCombat || !canThrowBomb) return;

        var (throwVelocity, _) = GetStrengthAndVelocity();

        int bombIndex = Array.IndexOf(bombTypes, selectedBomb);
        if (bombIndex == -1) return;

        GetComponent<AudioSource>().PlayOneShot(GameManager.instance.sfxController.GetAudioClip(SFX.throwBomb));

        ThrowBombServerRpc(rb.position, throwVelocity, bombIndex);
    }

    [Rpc(SendTo.Owner)]
    private void UseBombRpc()
    {
        UseBomb?.Invoke();
    }
    
    [Rpc(SendTo.Server)]
    private void PlaceBombServerRpc(int bombIndex)
    {
        if (bombIndex < 0 || bombIndex >= bombTypes.Length) return;

        BombSO bombData = bombTypes[bombIndex];

        // If there's no existing bomb prefab, stop the script and return an error.
        if (bombPrefab == null)
        {
            Debug.LogError("There's no available bomb prefab.");
            return;
        }

        // Ask the server to spawn a bomb at the player's location after getting confirmation.
        Vector2 spawnPosition = transform.position;
        GameObject bombInstance = Instantiate(bombPrefab, spawnPosition, Quaternion.identity);

        // Only spawn a bomb network object if the bomb has a network object component.
        NetworkObject bombNetworkObject = bombInstance.GetComponent<NetworkObject>();
        if (bombNetworkObject != null)
        {
            bombNetworkObject.Spawn(true);
        }
        else
        {
            Debug.LogError("The bomb is missing a network object component.");
            Destroy(bombInstance);
        }

        Bomb bombComponent = bombInstance.GetComponent<Bomb>();

        if (bombComponent != null)
        {
            bombComponent.InitializeAndThrow(Vector2.zero, bombData);

            UseBombRpc();
        }
    }

    [Rpc(SendTo.Server)]
    private void ThrowBombServerRpc(Vector2 spawnPosition, Vector2 throwVelocity, int bombIndex)
    {
        if (bombIndex < 0 || bombIndex >= bombTypes.Length) return;

        BombSO bombData = bombTypes[bombIndex];

        if (bombPrefab == null)
        {
            Debug.LogError("There's no available bomb prefab.");
            return;
        }

        GameObject bombInstance = Instantiate(
            bombPrefab, spawnPosition, Quaternion.identity
        );

        NetworkObject bombNetworkObject =
            bombInstance.GetComponent<NetworkObject>();

        if (bombNetworkObject != null)
        {
            bombNetworkObject.Spawn(true);
        }
        else
        {
            Destroy(bombInstance);
        }

        Bomb bombComponent = bombInstance.GetComponent<Bomb>();

        if (bombComponent != null)
        {
            bombComponent.InitializeAndThrow(throwVelocity, bombData);

            UseBombRpc();
        }
    }
}
