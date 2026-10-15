using UnityEngine;

public class GunInteract : WeaponInteract
{
    [Header("Inventory")]
    [SerializeField] private InventoryGrid inventoryGrid;
    [SerializeField] private InventoryItem inventoryItem;

    protected override void HandleInteraction()
    {
        if (playerInRange == null)
        {
            return;
        }

        // Try to add the weapon to the inventory first.
        if (inventoryGrid != null && inventoryItem != null)
        {
            bool placed = inventoryGrid.PlaceItem(
                inventoryItem,
                inventoryItem.anchorPoint.x,
                inventoryItem.anchorPoint.y
            );

            if (!placed)
            {
                Debug.LogWarning(
                    "Could not place " +
                    inventoryItem.itemName +
                    " into the inventory."
                );

                return;
            }
        }

        // Equip the physical weapon.
        playerInRange.EquipWeapon(transform);

        Debug.Log("Picked up " + inventoryItem.itemName);
    }
}