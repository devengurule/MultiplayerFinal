using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private float moveSpeed;
    private Controls controls;
    private Vector2 moveInput;
    private Rigidbody2D rb;

    private bool canMove = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controls = new Controls();
    }
    private void FixedUpdate()
    {
        if (!IsOwner) return;

        rb.AddForce(moveInput * moveSpeed, ForceMode2D.Force);
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetworkManager.Singleton.SceneManager.OnSceneEvent += HandleSceneEvent;
        }

        if (!IsOwner) return;

        controls.PlayerMap.Enable();

        controls.PlayerMap.Move.performed += OnMove;
        controls.PlayerMap.Move.canceled += OnMoveCancelled;
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.SceneManager.OnSceneEvent -= HandleSceneEvent;
        }

        if (!IsOwner) return;

        controls.PlayerMap.Move.performed -= OnMove;
        controls.PlayerMap.Move.canceled -= OnMoveCancelled;

        controls.PlayerMap.Disable();
    }

    private void HandleSceneEvent(SceneEvent sceneEvent)
    {
        if (!IsServer) return;
        if (sceneEvent.SceneName != "GameField") return;
        if (sceneEvent.SceneEventType != SceneEventType.LoadEventCompleted) return;

        SpawningPadManager manager = FindAnyObjectByType<SpawningPadManager>();

        if (manager == null) return;

        Transform pad = manager.GetRandomPad();

        if (pad == null) return;

        MoveToSpawnPadRpc(pad.position);
    }

    [Rpc(SendTo.Owner)]
    private void MoveToSpawnPadRpc(Vector3 position)
    {
        //canMove = false;

        transform.position = position;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        if (!canMove) moveInput = Vector2.zero;
    }
    private void OnMoveCancelled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }

    [Rpc(SendTo.Owner)]
    public void ApplyKnockbackRpc(Vector3 direction, float knockbackForce)
    {
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
    }
}
