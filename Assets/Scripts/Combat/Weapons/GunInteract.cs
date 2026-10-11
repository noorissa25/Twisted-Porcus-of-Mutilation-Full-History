using UnityEngine;

public class GunInteract : WeaponInteract
{
    protected override void HandleInteraction()
    {
        if(playerInRange == null)
        {
            return;
        }

        playerInRange.EquipWeapon(transform);
    }
}