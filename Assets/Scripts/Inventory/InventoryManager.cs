using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryManager : NetworkBehaviour
{
    [SerializeField] private List<InventorySlot> inventorySlots;
    [SerializeField] private Slot currentSlot;
    public static event Action<bool, BombSO> PlaceBombDecision;
    public static event Action<bool, BombSO> ThrowBombDecision;
    private Controls controls;
    private int slotIndex;

    private void Awake()
    {
        controls = new Controls();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsClient) return;

        controls.PlayerMap.Enable();

        controls.PlayerMap.SwitchBombs.performed += SwitchSelectedSlot;

        PlayerCombat.RequestToPlaceBomb += CheckCanPlaceBomb;
        PlayerCombat.RequestToThrowBomb += CheckCanThrowBomb;
        PlayerCombat.UseBomb += BombUsed;
        CollectibleCollision.AddNewBomb += AddNewBomb;

        SetSlotIndex();

        // Set slot index to 0 if the currently selected slot doesnt exist
        slotIndex = slotIndex != -1 ? slotIndex : 0;
        
        UpdateSelectedSlot();
    }

    public override void OnNetworkDespawn()
    {
        if (!IsClient) return;

        controls.PlayerMap.SwitchBombs.performed -= SwitchSelectedSlot;

        controls.PlayerMap.Disable();

        PlayerCombat.RequestToPlaceBomb -= CheckCanPlaceBomb;
        PlayerCombat.RequestToThrowBomb -= CheckCanThrowBomb;
        PlayerCombat.UseBomb -= BombUsed;
        CollectibleCollision.AddNewBomb -= AddNewBomb;
    }

    private void CheckCanPlaceBomb()
    {
        int index = slotIndex % inventorySlots.Count;

        InventorySlot selectedSlot = inventorySlots[index];

        bool useDecision = CanUseBomb(selectedSlot);

        PlaceBombDecision?.Invoke(useDecision, selectedSlot.currentBomb);
    }

    private void CheckCanThrowBomb()
    {
        int index = slotIndex % inventorySlots.Count;

        InventorySlot selectedSlot = inventorySlots[index];

        bool useDecision = CanUseBomb(selectedSlot);

        ThrowBombDecision?.Invoke(useDecision, selectedSlot.currentBomb);
    }

    private bool CanUseBomb(InventorySlot selectedSlot)
    {
        return selectedSlot.CanUseBomb();
    }

    private void BombUsed()
    {
        int index = slotIndex % inventorySlots.Count;

        InventorySlot selectedSlot = inventorySlots[index];

        selectedSlot.UseBomb();
    }

    private void AddNewBomb(GameObject collectible, BombSO bomb)
    {
        foreach (InventorySlot slot in inventorySlots)
        {
            if (slot.currentBomb == null)
            {
                slot.AddBomb(bomb);

                collectible.GetComponent<BombCollectible>().DestroySelf();

                GetComponent<AudioSource>().PlayOneShot(GameManager.instance.sfxController.GetAudioClip(SFX.powerUp));

                return;
            }
        }
    }

    private void SwitchSelectedSlot(InputAction.CallbackContext context)
    {
        slotIndex++;
        UpdateSelectedSlot();
    }

    private void SetSlotIndex()
    {
        slotIndex = -1;

        for (int i = 0; i < inventorySlots.Count; i++)
        {
            if (inventorySlots[i].slotId == currentSlot)
            {
                slotIndex = i;

                return;
            }
        }
    }

    private void UpdateSelectedSlot()
    {
        // Turn off all highlights
        foreach(InventorySlot slot in inventorySlots)
        {
            slot.highlight.SetActive(false);
        }

        int index = slotIndex % inventorySlots.Count;

        // Turn on the selected slots highlight
        inventorySlots[index].highlight.SetActive(true);

        // Update the current slot id
        currentSlot = inventorySlots[index].slotId;
    }

    public BombSO GetCurrentBombData()
    {
        int index = slotIndex % inventorySlots.Count;

        return inventorySlots[index].currentBomb;
    }
}
