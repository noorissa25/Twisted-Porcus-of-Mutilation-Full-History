using UnityEngine;

public class ShotgunAmbush : MonoBehaviour
{
    public GameObject deadBody; //dead body on the table
    public GameObject pigMonster; //hidden monster
    private bool ambushTriggered = false;

    private void OnEnable()
    {
        ItemInteract.ItemPickedUp += OnItemPickedUp;
    }

    private void OnDisable()
    {
        ItemInteract.ItemPickedUp -= OnItemPickedUp;
    }

    private void OnItemPickedUp(string itemName)
    {
        if (itemName == "Shotgun" && !ambushTriggered)
        {
        ambushTriggered = true; //prevent multiple ambushes
        deadBody.SetActive(false); //hide the body went shotgun picked up
        pigMonster.SetActive(true); //activate the pig monster
        }
    }
}
