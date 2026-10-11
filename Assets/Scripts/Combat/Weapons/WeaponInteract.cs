using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponInteract : MonoBehaviour
{
    [SerializeField] Canvas interactCanvas;
    private PlayerControl playerControl;

    protected bool canHandleInteraction = false;

    private void Awake()
    {
        if (interactCanvas != null)
        {
            interactCanvas.gameObject.SetActive(false);
        }
    }

    private void AllowInteraction(bool interactionAllowed)
    {
        canHandleInteraction = interactionAllowed;

        if (interactCanvas != null)
        {
            interactCanvas.gameObject.SetActive(interactionAllowed);
        }
    }

    protected virtual void HandleInteraction()
    {
        // Overriden by children classes
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerControl = other.GetComponent<PlayerControl>();

        if (playerControl == null)
            playerControl = other.GetComponentInParent<PlayerControl>();

        if (playerControl == null)
            return;

        playerControl.interactWithObject += TryHandleInteraction;

        AllowInteraction(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (playerControl != null)
            playerControl.interactWithObject -= TryHandleInteraction;

        playerControl = null;
        AllowInteraction(false);
    }

    private void TryHandleInteraction()
    {
        if (canHandleInteraction)
            HandleInteraction();
    }

    private void OnDisable()
    {
        if (playerControl != null)
            playerControl.interactWithObject -= TryHandleInteraction;

        playerControl = null;
    }
}
