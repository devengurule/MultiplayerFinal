using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryManager : NetworkBehaviour
{
    [SerializeField] private List<InventorySlot> inventorySlots;
    [SerializeField] private Slot startingSlot;
    private Controls controls;
    private int slotIndex;

    private void Awake()
    {
        controls = new Controls();
    }

    public override void OnNetworkSpawn()
    {
        controls.PlayerMap.Enable();

        controls.PlayerMap.SwitchBombs.performed += SwitchSelectedSlot;

        SetSlotIndex();

        // Set slot index to 0 if the currently selected slot doesnt exist
        slotIndex = slotIndex != -1 ? slotIndex : 0;

        UpdateSelectedSlot();
    }

    public override void OnNetworkDespawn()
    {
        controls.PlayerMap.SwitchBombs.performed -= SwitchSelectedSlot;

        controls.PlayerMap.Disable();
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
            if (inventorySlots[i].slotId == startingSlot)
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
    }
}
