using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class SpawningPadManager : MonoBehaviour
{
    [field: SerializeField] public List<GameObject> spawnPads { get; private set; }

    public Transform GetRandomPad()
    {
        if (!NetworkManager.Singleton.IsServer) return null;

        ShuffleList(spawnPads);

        foreach (GameObject pad in spawnPads)
        {
            if (!pad.GetComponent<PadData>().isOccupied)
            {
                pad.GetComponent<PadData>().isOccupied = true;
                return pad.transform;
            }
        }
        return null;
    }

    private void ShuffleList(List<GameObject> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
        }
    }
}
