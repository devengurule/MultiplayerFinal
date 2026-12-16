using Unity.Netcode;
using UnityEngine;

public class Bomb : NetworkBehaviour
{
    [field: SerializeField] public int damage { get; private set; }
    [field: SerializeField] public float knockbackForce { get; private set; }
    [field: SerializeField] public float aoeRadius { get; private set; }
    [field: SerializeField] public float timer { get; private set; }
    [SerializeField] public SpriteRenderer sr;
    [SerializeField] public BombFlash flash;
    private GameObject Explosion;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Explosion = Resources.Load<GameObject>("Explosion");
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer) { Invoke(nameof(Explode), timer); }
    }

    // InitializeAndThrow is the method used for making instances of bombs.
    public void InitializeAndThrow(Vector2 throwVelocity, BombSO bombData)
    {
        sr.color = bombData.color;
        transform.localScale = bombData.scale;
        damage = bombData.damage;
        knockbackForce = bombData.knockback;
        aoeRadius = bombData.radius;

        if (rb != null)
        {
            rb.linearVelocity = throwVelocity;
        }

        flash.StartFlashing();
    }

    private void Explode()
    {
        if (!IsServer) return;

        Collider2D[] collider = Physics2D.OverlapCircleAll(transform.position, aoeRadius);

        foreach (Collider2D col in collider)
        {
            if (col.TryGetComponent<PlayerMovement>(out var movement) &&
                col.TryGetComponent<HPController>(out var hp))
            {
                Vector2 knockBackDirection = (col.transform.position - transform.position).normalized;
                movement.ApplyKnockbackRpc(knockBackDirection, knockbackForce);
                hp.TakeDamageRpc(damage);
            }
            else if (col.TryGetComponent<DestructibleObject>(out var destruct))
            {
                destruct.TakeDamageRpc(damage);
            }
        }
        ExplosionAnimClientRpc(transform.position, new Vector3 (aoeRadius, aoeRadius, 1f));
        NetworkObject.Despawn(true);
    }

    // This handles the explosion animation, which is purely client-side.
    [Rpc(SendTo.ClientsAndHost)]
    private void ExplosionAnimClientRpc(Vector2 blastPosition, Vector3 radius)
    {
        if (Explosion == null) { return; };

        GameObject ExplosionAnim = Instantiate(Explosion, blastPosition, transform.rotation);
        ExplosionAnim.GetComponent<ExplodeAnimation>().peakRadius = radius;
    }
}