using Unity.Netcode;
using UnityEngine;

public class SpawnCollectibles : NetworkBehaviour
{
    [SerializeField] private int initalCollectibleCount;
    [SerializeField] private float spawningRadius;
    [SerializeField] private GameObject collectiblePrefab;
    [SerializeField] private Transform collectibleFolder;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        NetworkManager.Singleton.SceneManager.OnSceneEvent += HandleSceneEvent;
    }
    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.SceneManager.OnSceneEvent -= HandleSceneEvent;
        }

        base.OnNetworkDespawn();
    }

    private void HandleSceneEvent(SceneEvent sceneEvent)
    {
        if (sceneEvent.SceneName != "GameField") return;

        if (sceneEvent.SceneEventType != SceneEventType.LoadEventCompleted) return;

        SpawnInitalCollectibles();
    }

    private void SpawnInitalCollectibles()
    {
        int spawnCounter = 0;
        int attempts = 0;
        int maxAttempts = initalCollectibleCount * 100;

        while (spawnCounter < initalCollectibleCount && attempts < maxAttempts)
        {
            attempts++;

            Debug.Log(attempts);

            Vector2 testPos = GetRandomPoint();

            Collider2D[] hits = Physics2D.OverlapCircleAll(testPos, 0.35f, LayerMask.GetMask("Default"));

            if (hits.Length > 0) continue;

            GameObject collectible = Instantiate(collectiblePrefab, testPos, Quaternion.identity);
            NetworkObject collectibleObject = collectible.GetComponent<NetworkObject>();
            collectibleObject.TrySetParent(collectibleFolder, true);

            if (collectibleObject != null)
            {
                collectibleObject.Spawn(true);
            }

            spawnCounter++;
        }
    }

    private Vector2 GetRandomPoint()
    {
        return (Vector2)transform.position + Random.insideUnitCircle * spawningRadius;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawningRadius);
    }
}
