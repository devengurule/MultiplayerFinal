using Unity.Netcode;
using UnityEngine;

public class Bomb : NetworkBehaviour
{
    [SerializeField] public SpriteRenderer sr;
    [SerializeField] public BombFlash flash;
    public int damage { get; private set; }
    public float knockbackForce { get; private set; }
    public float aoeRadius { get; private set; }
    public float timer { get; private set; }
    private GameObject Explosion;
    private Rigidbody2D rb;
    private SFX sfxId;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Explosion = Resources.Load<GameObject>("Explosion");
    }

    // InitializeAndThrow is the method used for making instances of bombs.
    public void InitializeAndThrow(Vector2 throwVelocity, BombSO bombData)
    {
        damage = bombData.damage;
        knockbackForce = bombData.knockback;
        aoeRadius = bombData.radius;
        sfxId = bombData.sfxId;

        if (rb != null)
        {
            rb.linearVelocity = throwVelocity;
        }

        InitalizeBombVisualsRpc(bombData.color, bombData.scale, timer);

        if (IsServer) { Invoke(nameof(Explode), bombData.explosionDelay); }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void InitalizeBombVisualsRpc(Color color, Vector3 scale, float explosionDelay)
    {
        sr.color = color;
        transform.localScale = scale;
        timer = explosionDelay;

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

        ExplosionAnimClientRpc(transform.position, new Vector3 (aoeRadius, aoeRadius, 1f), sfxId);
        NetworkObject.Despawn(false);
        Destroy(gameObject);
    }

    // This handles the explosion animation, which is purely client-side.
    [Rpc(SendTo.ClientsAndHost)]
    private void ExplosionAnimClientRpc(Vector2 blastPosition, Vector3 radius, SFX sfxId)
    {
        if (Explosion == null) { return; };

        GameObject ExplosionAnim = Instantiate(Explosion, blastPosition, transform.rotation);
        ExplosionAnim.GetComponent<ExplodeAnimation>().peakRadius = radius;
        ExplosionAnim.GetComponent<ExplodeAnimation>().sfxId = sfxId;
    }
}