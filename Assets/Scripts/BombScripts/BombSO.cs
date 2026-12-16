using UnityEngine;

[CreateAssetMenu(fileName = "BombType", menuName = "ScriptableObjects/Bomb Types")]
public class BombSO : ScriptableObject
{
    [field: SerializeField] public SFX sfxId { get; private set; }
    [field: SerializeField] public Color color { get; private set; }
    [field: SerializeField] public Vector3 scale { get; private set; }
    [field: SerializeField] public Sprite icon { get; private set; }
    [field: SerializeField] public int baseAmount { get; private set; }
    [field: SerializeField] public bool isUnlimited { get; private set; }
    [field: SerializeField] public int damage { get; private set; }
    [field: SerializeField] public float radius { get; private set; }
    [field: SerializeField] public float knockback { get; private set; }
    [field: SerializeField] public float explosionDelay { get; private set; }
    [field: SerializeField] public float cooldown { get; private set; }
    [field: SerializeField] public float recharge { get; private set; }
}
