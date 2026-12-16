using System.Collections.Generic;
using UnityEngine;

public class BombCollectible : MonoBehaviour
{
    [SerializeField] private Dictionary<BombSO, float> bombList = new Dictionary<BombSO, float>();
}
