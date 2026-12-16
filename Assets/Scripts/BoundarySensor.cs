using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;
using System.Collections;
using System;

public class BoundarySensor : NetworkBehaviour
{
    public static event Action<ulong> PlayerLeftCircle;
    public static event Action<ulong> PlayerEnteredCircle;

    public const float DAMAGE_DELAY = 3.0f;

    private Dictionary<ulong, Coroutine> _playerTimers = new();


    private void Start()
    {
        if (IsServer)
        {
            foreach (ulong player in NetworkManager.ConnectedClientsIds)
            {
                _playerTimers.Add(player, null);
            }
        }
        else
        {
            foreach (ulong player in NetworkManager.ConnectedClientsIds)
            {
                if (player == NetworkManager.Singleton.LocalClientId) _playerTimers.Add(player, null);
            }
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsServer)
        {
            if (TryGetComponent<HPController>(out HPController player))
            {
                if (_playerTimers[player.OwnerClientId] != null)
                {
                    StopCoroutine(_playerTimers[player.OwnerClientId]);
                    PlayerEnteredCircle?.Invoke(player.OwnerClientId);
                }
            }
        }
        else
        {
            if (TryGetComponent<HPController>(out HPController player))
            {
                if (player.OwnerClientId == NetworkManager.Singleton.LocalClientId)
                {
                    if (_playerTimers[player.OwnerClientId] != null)
                    {
                        StopCoroutine(_playerTimers[player.OwnerClientId]);
                    }
                    PlayerEnteredCircle?.Invoke(player.OwnerClientId);
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (IsServer)
        {
            if (TryGetComponent<HPController>(out HPController player))
            {
                _playerTimers[player.OwnerClientId] = StartCoroutine(DamageTimer(DAMAGE_DELAY, player));
                PlayerLeftCircle?.Invoke(player.OwnerClientId);
            }
        }
        else
        {
            if (TryGetComponent<HPController>(out HPController player))
            {
                if (player.OwnerClientId == NetworkManager.Singleton.LocalClientId)
                {
                    PlayerLeftCircle?.Invoke(player.OwnerClientId);
                }
            }
        }
    }

    private IEnumerator DamageTimer(float secondsUntilDamage, HPController player)
    {
        yield return new WaitForSeconds(secondsUntilDamage);
        player.TakeDamageRpc(1);
    }
}
