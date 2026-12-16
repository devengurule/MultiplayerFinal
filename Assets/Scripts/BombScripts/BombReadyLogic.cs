using UnityEngine;
using Unity.Netcode;
using System;

public class BombReadyLogic : NetworkBehaviour
{
    [SerializeField] private float bombDelay = 0.25f;
    private float _cooldownTimer = 0.0f;

    [SerializeField] private float rechargeTime = 1.0f;
    private float _rechargeTimer = 0.0f;

    [SerializeField] private int bombCount = 6;
    public int BombCount
    {
        get => bombCount;
        private set
        {
            bombCount = value;
            countUpdated?.Invoke(bombCount);
        }
    }

    public Action<int> countUpdated;

    [SerializeField] private int maxBombs = 6;

    private void Start()
    {
        _rechargeTimer = rechargeTime;
        BombCount = BombCount;
    }

    public bool IsReady()
    {
        if (_cooldownTimer > 0.0f) return false;
        if (BombCount <= 0) return false;

        return true;
    }

    public void BombUsed()
    {
        BombCount--;
        _cooldownTimer = bombDelay;
    }

    private void Update()
    {
        if (!IsOwner) return;

        if (_cooldownTimer > 0.0f)
        {
            _cooldownTimer -= Time.deltaTime;
        }

        if (BombCount < maxBombs)
        {
            _rechargeTimer -= Time.deltaTime;

            if (_rechargeTimer <= 0.0f)
            {
                BombCount += 1;
                _rechargeTimer = rechargeTime;
            }
        }
    }
}
