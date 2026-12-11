using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCursor : MonoBehaviour
{
    [SerializeField] private InputActionReference pointAction;
    [SerializeField] private Transform playerTransform;
    private Camera mainCam;
    //private float maxReach = 5f; // THIS IS HARD-CODED. In a more polished project, this value would be taken from PlayerCombat.cs.

    private void Awake()
    {
        mainCam = Camera.main;
    }

    private void OnEnable()
    {
        pointAction?.action.Enable();
    }

    private void OnDisable()
    {
        pointAction?.action.Disable();
    }

    private void Update()
    {
        Vector2 screenPos = pointAction != null
            ? pointAction.action.ReadValue<Vector2>()
            : Pointer.current != null
                ? Pointer.current.position.ReadValue()
                : Vector2.zero;

        if (mainCam == null)
        {
            mainCam = Camera.main;
            if (mainCam == null) return;
        }

        float depth = Mathf.Abs(mainCam.transform.position.z);
        Vector3 worldPos3D = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
        Vector2 worldPos = new Vector2(worldPos3D.x, worldPos3D.y);
        Vector2 centerPos = playerTransform != null ? (Vector2)playerTransform.position : Vector2.zero;
        // Vector2 offset = worldPos - centerPos;
        // Vector2 clampedOffset = Vector2.ClampMagnitude(offset, maxReach);
        // Vector2 clampedPos = centerPos + clampedOffset;

        transform.position = new Vector3(worldPos.x, worldPos.y, transform.position.z);
    }
}
