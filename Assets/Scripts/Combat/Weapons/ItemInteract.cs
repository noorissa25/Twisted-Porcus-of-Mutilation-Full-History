using UnityEngine;
using GDS.Core;
using GDS.Core.UGUI;

public class ItemInteract : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Canvas interactCanvas;

    [Header("Inventory")]
    [SerializeField] private ListBagView inventory;
    [SerializeField] private ItemBase itemBase;

    protected PlayerControl playerInRange { get; private set; }

    protected virtual void Awake()
    {
        if (interactCanvas != null)
        {
            interactCanvas.gameObject.SetActive(false);
        }
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        PlayerControl detectedPlayer =
            other.GetComponentInParent<PlayerControl>();

        if (detectedPlayer == null)
        {
            return;
        }

        if (playerInRange == detectedPlayer)
        {
            return;
        }

        playerInRange = detectedPlayer;

        playerInRange.SetNearbyInteractable(this);

        if (interactCanvas != null)
        {
            interactCanvas.gameObject.SetActive(true);
        }

        Debug.Log(name + ": Player entered interaction range.");
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        PlayerControl detectedPlayer =
            other.GetComponentInParent<PlayerControl>();

        if (detectedPlayer == null ||
            detectedPlayer != playerInRange)
        {
            return;
        }

        playerInRange.ClearNearbyInteractable(this);

        playerInRange = null;

        if (interactCanvas != null)
        {
            interactCanvas.gameObject.SetActive(false);
        }

        Debug.Log(name + ": Player left interaction range.");
    }

    public void Interact()
    {
        if (playerInRange == null)
        {
            return;
        }

        HandleInteraction();
    }

    protected virtual void HandleInteraction()
    {
        if (inventory == null)
        {
            Debug.LogError(
                "No inventory assigned to " + gameObject.name
            );
            return;
        }

        if (itemBase == null)
        {
            Debug.LogError("No ItemBase assigned to " + gameObject.name);
            return;
        }

        if (inventory.Bag == null)
        {
            Debug.LogError(
                $"Inventory ListBag is null!\n" +
                $"ItemInteract object: {gameObject.name}\n" +
                $"ItemInteract ID: {GetInstanceID()}\n" +
                $"Inventory reference: {inventory.name}\n" +
                $"Inventory ID: {inventory.GetInstanceID()}"
            );
            return;
        }

        Item item = itemBase.CreateItem();

        var result = inventory.Bag.Add(item);

        Debug.Log(
            $"Picked up {item.Name}: {result}"
        );

        //Destroy(gameObject);
    }

    protected virtual void OnDisable()
    {
        if (playerInRange != null)
        {
            playerInRange.ClearNearbyInteractable(this);
            playerInRange = null;
        }
    }
}