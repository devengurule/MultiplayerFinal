using System;
using Unity.Netcode;
using UnityEngine;

public class CollectibleCollision : NetworkBehaviour
{
    public static event Action<BombSO> AddNewBomb;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsOwner) return;

        if (collision.gameObject.tag == "Collectible")
        {
            BombSO bomb = collision.gameObject.GetComponent<BombCollectible>().GetBomb();

            AddNewBomb?.Invoke(bomb);

            collision.gameObject.GetComponent<BombCollectible>().DestroySelf();
        }
    }
}
