using UnityEngine;

namespace MagiciansForHire.UI
{
    // Keeps the inventory on top of the other screen UI while it's open.
    //
    // The quest objective box, the door/notification prompts and Paul's dialogue are all on their own
    // canvases with the same draw order as the inventory's canvas, so they could show up over the inventory.
    // While the inventory is open, this raises its canvas above them, and puts it back when it closes
    // (so the health bar and HUD don't end up over the pause menu or anything else).
    //
    // Things that should still show over the inventory are drawn higher already:
    // the ammo HUD (5), keys list (8), dragged item (90) and item tooltips (100).
    //
    // Setup: put this on the Player next to PlayerControl. Nothing in the scene needs to change.

    public class InventoryOnTop : MonoBehaviour
    {
        [Tooltip("The player. Found automatically if left empty.")]
        [SerializeField] private PlayerControl player;
        [Tooltip("Draw order of the inventory's canvas while it's open. Above the quest box and prompts (0), below the ammo HUD (5).")]
        [SerializeField] private int sortOrderWhileOpen = 4;

        private Canvas inventoryCanvas;
        private int normalSortOrder;
        private bool raised;

        private void Start()
        {
            if (player == null)
            {
                player = GetComponentInParent<PlayerControl>();
            }
            if (player == null)
            {
                player = FindFirstObjectByType<PlayerControl>();
            }

            if (player == null || player.inventoryPanel == null)
            {
                Debug.LogWarning($"{name}: InventoryOnTop couldn't find the inventory panel, so it does nothing.", this);
                return;
            }

            // The panel is hidden at the start, so look through inactive objects too
            Canvas canvas = player.inventoryPanel.GetComponentInParent<Canvas>(true);
            if (canvas != null)
            {
                inventoryCanvas = canvas.rootCanvas;
                normalSortOrder = inventoryCanvas.sortingOrder;
            }
        }

        private void Update()
        {
            if (inventoryCanvas == null || player == null)
            {
                return;
            }

            bool open = player.IsInventoryOpen;
            if (open != raised)
            {
                SetRaised(open);
            }
        }

        private void OnDisable()
        {
            // Never leave the HUD stuck on top
            if (raised)
            {
                SetRaised(false);
            }
        }

        private void SetRaised(bool raise)
        {
            raised = raise;
            inventoryCanvas.sortingOrder = raise ? Mathf.Max(sortOrderWhileOpen, normalSortOrder) : normalSortOrder;
        }
    }
}
