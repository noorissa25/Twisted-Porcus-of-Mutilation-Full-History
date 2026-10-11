using UnityEngine;

public class GunInteract : WeaponInteract
{
    protected override void HandleInteraction()
    {
        Debug.Log("You interacted with the Gun!");
    }
}