using System.Collections.Generic;
using GDS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MagiciansForHire.UI
{
    // YP: When the mouse is over an item in the inventory, shows a small box with the item's name and what it does.
    // YP: Descriptions are matched with the item's Name field (like "Green Healing Item"). Edit them in the Inspector.

    public class ItemTooltip : MonoBehaviour
    {
        [System.Serializable]
        public class ItemDescription
        {
            public string itemName;
            [TextArea(2, 4)] public string description;
        }

        [SerializeField] private List<ItemDescription> descriptions = new List<ItemDescription>()
        {
            new ItemDescription() { itemName = "Green Healing Item", description = "A green herb. Heals 90 HP over 60 seconds.\n+5% damage, -8% armor.\nPut it in the Healing Item slot to use it." },
            new ItemDescription() { itemName = "Red Healing Item", description = "A red herb. Heals 50 HP over 30 seconds.\n-10% damage.\nPut it in the Healing Item slot to use it." },
            new ItemDescription() { itemName = "Blue Healing Item", description = "A blue herb. Heals 10 HP over 10 seconds.\n+15% armor.\nPut it in the Healing Item slot to use it." },
            new ItemDescription() { itemName = "Shotgun", description = "Fires a spread of pellets. Strong up close.\nHolds 5 shells.\nPut it in the Weapon slot to use it." },
            new ItemDescription() { itemName = "Revolver", description = "A fast firing handgun.\nHolds 12 rounds.\nPut it in the Weapon slot to use it." },
        };

        [Tooltip("ItemTooltip::font: Font for the box. Uses the TextMeshPro default if left empty.")]
        [SerializeField] private TMP_FontAsset font;

        [SerializeField] private float fontSize = 24f;
        [SerializeField] private Color textColor = new Color(0.84f, 0.72f, 0.55f, 1f);
        [SerializeField] private Color backgroundColor = new Color(0.05f, 0.04f, 0.04f, 0.9f);

        [Tooltip("ItemTooltip::boxWidth: Max width of the box in pixels. Long text wraps to the next line.")]
        [SerializeField] private float boxWidth = 380f;

        [Tooltip("ItemTooltip::mouseOffset: Where the box sits compared to the mouse.")]
        [SerializeField] private Vector2 mouseOffset = new Vector2(20f, -20f);

        private const float Padding = 12f;

        private RectTransform canvasRect;
        private RectTransform boxRect;
        private TextMeshProUGUI boxText;
        private PointerEventData pointerData;
        private readonly List<RaycastResult> raycastResults = new List<RaycastResult>();

        private void Start()
        {
            // YP: Sorting order 100 keeps the box on top of the inventory
            Canvas canvas = HudBuilder.MakeCanvas(transform, "ItemTooltipCanvas", 100);
            canvasRect = (RectTransform)canvas.transform;

            // YP: Dark background box. The top left corner follows the mouse.
            GameObject boxObject = new GameObject("TooltipBox");
            boxObject.transform.SetParent(canvas.transform, false);
            Image background = boxObject.AddComponent<Image>();
            background.color = backgroundColor;
            background.raycastTarget = false;
            boxRect = background.rectTransform;
            boxRect.pivot = new Vector2(0f, 1f);

            // YP: The text fills the box, leaving some padding on every side
            boxText = HudBuilder.MakeText(boxObject.transform, "TooltipText", font, fontSize, textColor);
            RectTransform textRect = boxText.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(Padding, Padding);
            textRect.offsetMax = new Vector2(-Padding, -Padding);

            boxObject.SetActive(false);
        }

        private void Update()
        {
            if (boxRect == null)
            {
                return;
            }

            Item item = GetItemUnderMouse();
            if (item == null)
            {
                boxRect.gameObject.SetActive(false);
                return;
            }

            boxRect.gameObject.SetActive(true);
            boxText.text = "<b>" + item.Name + "</b>\n" + GetDescription(item.Name);

            // YP: Size the box to fit the text
            Vector2 textSize = boxText.GetPreferredValues(boxText.text, boxWidth - Padding * 2f, 0f);
            boxRect.sizeDelta = new Vector2(boxWidth, textSize.y + Padding * 2f);

            MoveBoxToMouse();
        }

        // YP: Asks the UI what is under the mouse and returns the first inventory item it finds
        private Item GetItemUnderMouse()
        {
            if (EventSystem.current == null || Mouse.current == null)
            {
                return null;
            }

            if (pointerData == null)
            {
                pointerData = new PointerEventData(EventSystem.current);
            }

            pointerData.position = Mouse.current.position.ReadValue();
            raycastResults.Clear();
            EventSystem.current.RaycastAll(pointerData, raycastResults);

            foreach (RaycastResult result in raycastResults)
            {
                // YP: Inventory and equipment slots (GDS SlotView) know which item they are holding
                IItemContext slot = result.gameObject.GetComponentInParent<IItemContext>();
                if (slot != null && slot.Item != null)
                {
                    return slot.Item;
                }
            }

            return null;
        }

        private string GetDescription(string itemName)
        {
            foreach (ItemDescription entry in descriptions)
            {
                if (entry.itemName == itemName)
                {
                    return entry.description;
                }
            }

            return "No description yet.";
        }

        // YP: Puts the box next to the mouse, but keeps it inside the screen
        private void MoveBoxToMouse()
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, mousePosition, null, out Vector2 localPoint);

            Vector2 position = localPoint + mouseOffset;
            position.x = Mathf.Min(position.x, canvasRect.rect.xMax - boxRect.rect.width);
            position.y = Mathf.Max(position.y, canvasRect.rect.yMin + boxRect.rect.height);

            boxRect.anchoredPosition = position;
        }
    }
}
