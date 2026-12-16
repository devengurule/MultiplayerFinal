using System.Collections.Generic;
using UnityEngine;

public class SpawningPadManager : MonoBehaviour
{
    [field: SerializeField] public List<Transform> spawnPosition { get; private set; }
}
