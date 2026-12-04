using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [SerializeField] private float rotationMultiplier = 70f;

    private Vector3 previousPosition;

    private void OnEnable()
    {
        previousPosition = transform.position;
    }

    private void LateUpdate()
    {
        float distance = Vector3.Distance(
            transform.position,
            previousPosition
        );

        transform.Rotate(0, 0, distance * rotationMultiplier);

        previousPosition = transform.position;
    }
}