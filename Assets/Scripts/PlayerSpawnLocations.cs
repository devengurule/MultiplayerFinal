using UnityEngine;

public class PlayerSpawnLocations : MonoBehaviour
{
    [SerializeField] private float SpawningRingRadius;
    




    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, SpawningRingRadius);
    }
}
