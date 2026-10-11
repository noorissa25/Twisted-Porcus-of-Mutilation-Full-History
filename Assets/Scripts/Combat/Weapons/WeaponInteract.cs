
using UnityEngine;

public class WeaponInteract : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Canvas interactCanvas;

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
            return;

        if (playerInRange == detectedPlayer)
            return;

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
            return;

        HandleInteraction();
    }

    protected virtual void HandleInteraction()
    {
        Debug.Log("Interacted with " + gameObject.name);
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
