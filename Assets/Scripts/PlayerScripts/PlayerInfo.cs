using System;
using Unity.Netcode;

public class PlayerInfo : NetworkBehaviour
{
    public static Action<PlayerInfo, ulong> PlayerObjectSpawned;
    public static Action<PlayerInfo, ulong> PlayerObjectDestroyed;

    public override void OnNetworkSpawn()
    {
        PlayerObjectSpawned?.Invoke(this, OwnerClientId);
    }

    public override void OnNetworkDespawn()
    {
        PlayerObjectDestroyed?.Invoke(this, OwnerClientId);
    }
}
