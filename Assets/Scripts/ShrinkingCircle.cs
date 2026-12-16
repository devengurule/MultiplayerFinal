using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Components;

public class ShrinkingCircle : NetworkBehaviour
{
    [SerializeField] private float MINIMUM_DIAMETER = 10.0f;
    private float _shrinkSpeed = 1.0f;

    private void Update()
    {
        if (IsServer)
        {
            if (transform.localScale.x <= MINIMUM_DIAMETER)
            {
                this.enabled = false;
                return;
            }
            
            float newScale = transform.localScale.x - _shrinkSpeed * Time.deltaTime;

            if (newScale < MINIMUM_DIAMETER) newScale = MINIMUM_DIAMETER;

            transform.localScale = Vector3.one * newScale;
        }
    }
}
