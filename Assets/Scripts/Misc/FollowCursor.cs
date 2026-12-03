using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCursor : MonoBehaviour
{
    [SerializeField] private InputActionReference pointAction;
    private Camera mainCam;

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

    // TODO: Clamp Cursor so it follows the player, and can only go at the max of the player's throwing range.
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
        Vector3 worldPos = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
        transform.position = new Vector3(worldPos.x, worldPos.y, transform.position.z);
    }
}
