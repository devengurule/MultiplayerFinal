using UnityEngine;

[CreateAssetMenu(fileName = "BombType", menuName = "ScriptableObjects/Bomb Types")]
public class BombSO : ScriptableObject
{
    [SerializeField] private Sprite icon;
    [SerializeField] private int damage;
}
