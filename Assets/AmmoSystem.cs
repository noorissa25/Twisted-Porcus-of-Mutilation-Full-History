using UnityEngine;
// using UnityPipeline.Microsoft.CodeAnalysis.CSharp.Syntax;

public class AmmoSystem : ItemInteract
{

    public WeaponType weaponType = WeaponType.Shotgun;

    public int ammoAmount = 15;

    protected override void HandleInteraction()
    {
        Debug.Log($"HandleInteraction called. playerInRange: {playerInRange}");
        if (playerInRange == null)
        {
            return;
        }

        if (playerInRange.AddAmmo(weaponType, ammoAmount))
        {
            playerInRange.ClearNearbyInteractable(this);
            Destroy(gameObject);
        }
    }
}
