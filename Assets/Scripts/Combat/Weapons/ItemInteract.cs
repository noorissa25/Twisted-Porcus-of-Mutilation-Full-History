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

    // Raised with the item's name whenever something goes into the inventory (ControlHints uses it to explain how to equip)
    public static event System.Action<string> ItemPickedUp;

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

        // Hide the one on the floor once it's in the inventory, so it doesn't stay floating there.
        // It's only made invisible and untouchable, not destroyed or turned off, because
        // EquipmentController makes the gun in the player's hand by copying this object,
        // and the player's gunshot sound plays from this object's AudioSource.
        if (result is GDS.Core.Events.PlaceItemSuccess)
        {
            HideOnFloor();

            if (ItemPickedUp != null)
            {
                ItemPickedUp.Invoke(item.Name);
            }
        }
    }

    private void HideOnFloor()
    {
        Transform itemSparkle = transform.Find("ItemSparkle"); //need to hide sparkles
        if (itemSparkle != null)
        {
            itemSparkle.gameObject.SetActive(false);
        }
        foreach (Renderer itemRenderer in GetComponentsInChildren<Renderer>(true))
        {
            itemRenderer.enabled = false;
        }

        // No colliders = it can't be picked up again or bumped into
        foreach (Collider itemCollider in GetComponentsInChildren<Collider>(true))
        {
            itemCollider.enabled = false;
        }

        // Without colliders it would fall through the floor, so keep it where it is
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null)
        {
            body.isKinematic = true;
        }

        if (interactCanvas != null)
        {
            interactCanvas.gameObject.SetActive(false);
        }

        if (playerInRange != null)
        {
            playerInRange.ClearNearbyInteractable(this);
            playerInRange = null;
        }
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