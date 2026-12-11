using TMPro;
using UnityEngine;
using Unity.Netcode;

public class BombCountText : NetworkBehaviour
{
    [SerializeField] private TMP_Text _countText;

    private BombReadyLogic brl;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            _countText.enabled = false;
            return;
        }
        else
        {
            Debug.LogAssertion("THERE IS AN OWNER!");
            _countText.enabled = true;
        }

        brl = GetComponent<BombReadyLogic>();
        brl.countUpdated += OnCountChange;
    }

    private void OnCountChange(int count)
    {
        UpdateCountText(count);
    }

    private void UpdateCountText(int newCount)
    {
        _countText.text = $"{newCount}";
    }

    public override void OnNetworkDespawn()
    {
        if (brl != null)
        {
            brl.countUpdated -= OnCountChange;
        }
    }
}
