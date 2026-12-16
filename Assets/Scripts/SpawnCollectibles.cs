using System.Collections;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnCollectibles : NetworkBehaviour
{
    [SerializeField] private int maxNumOfCollectibles;
    [SerializeField] private int initalCollectibleCount;
    [SerializeField] private int respawnAmount;
    [SerializeField] private float respawnDelay;
    [SerializeField] private float spawningRadius;
    [SerializeField] private GameObject collectiblePrefab;
    [SerializeField] private Transform collectibleFolder;

    private int totalNumOfCollectibles;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        if (gameObject.scene.name == "LobbyScene")
        {
            SpawnAmountOfCollectibles(initalCollectibleCount);
        }
        else
        {
            NetworkManager.Singleton.SceneManager.OnSceneEvent += HandleSceneEvent;
        }

        BombCollectible.CollectibleCollected += CollectedCollectible;
    }
    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.SceneManager.OnSceneEvent -= HandleSceneEvent;
        }
        
        NetworkManager.Singleton.SceneManager.OnSceneEvent -= HandleSceneEvent;
        
        base.OnNetworkDespawn();
    }

    private void HandleSceneEvent(SceneEvent sceneEvent)
    {
        if (sceneEvent.SceneName != "GameField" && sceneEvent.SceneName != "LobbyScene") return;

        if (sceneEvent.SceneEventType != SceneEventType.LoadEventCompleted) return;

        SpawnAmountOfCollectibles(initalCollectibleCount);
    }

    private void SpawnAmountOfCollectibles(int amount)
    {
        int spawnCounter = 0;
        int attempts = 0;
        int maxAttempts = amount * 100;

        while (spawnCounter < amount && attempts < maxAttempts)
        {
            attempts++;

            Vector2 testPos = GetRandomPoint();

            Collider2D[] hits = Physics2D.OverlapCircleAll(testPos, 0.35f, LayerMask.GetMask("Default"));

            if (hits.Length > 0) continue;
            if (totalNumOfCollectibles > maxNumOfCollectibles) return;

            GameObject collectible = Instantiate(collectiblePrefab, testPos, Quaternion.identity, collectibleFolder);
            NetworkObject collectibleObject = collectible.GetComponent<NetworkObject>();

            if (collectibleObject != null)
            {
                collectibleObject.Spawn(true);
            }

            spawnCounter++;
            totalNumOfCollectibles++;
        }

        StartCoroutine(RespawnDelay());
    }

    private IEnumerator RespawnDelay()
    {
        yield return new WaitForSeconds(respawnDelay);

        SpawnAmountOfCollectibles(respawnAmount);
    }

    private Vector2 GetRandomPoint()
    {
        return (Vector2)transform.position + Random.insideUnitCircle * spawningRadius;
    }

    private void CollectedCollectible()
    {
        totalNumOfCollectibles--;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawningRadius);
    }
}
