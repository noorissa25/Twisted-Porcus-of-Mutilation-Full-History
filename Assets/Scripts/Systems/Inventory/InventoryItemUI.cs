using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItemUI : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler, 
    IEndDragHandler
{
    [Header("References")]
    public InventoryGrid inventoryGrid;
    public InventoryItem inventoryItem;

    private RectTransform rectTransform;

    private Vector2 originalPosition;
    private Vector2 dragOffset;
    private Image image; 

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (inventoryGrid == null || inventoryItem == null)
        {
            Debug.LogWarning("InventoryItemUI is missing references.");
            return;
        }

        originalPosition = rectTransform.anchoredPosition;

        RectTransform parentRect =
            rectTransform.parent as RectTransform;

        if (parentRect != null)
        {
            Vector2 mousePosition;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect,
                eventData.position,
                eventData.pressEventCamera,
                out mousePosition))
            {
                dragOffset =
                    rectTransform.anchoredPosition - mousePosition;
            }
        }

        inventoryGrid.RemoveItem(inventoryItem);

        rectTransform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransform parentRect =
            rectTransform.parent as RectTransform;

        if (parentRect == null)
        {
            return;
        }

        Vector2 mousePosition;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out mousePosition))
        {
            rectTransform.anchoredPosition = mousePosition + dragOffset;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (inventoryGrid == null || inventoryItem == null)
        {
            return;
        }

        // Find the closest grid position.
        Vector2Int closestCell = inventoryGrid.GetClosestCellFromUIPosition(
            eventData.position,
            inventoryItem
            );

        bool placed = inventoryGrid.PlaceItem(
            inventoryItem,
            closestCell.x,
            closestCell.y);

        if (!placed)
        {
            // Restore the item to its previous location.
            inventoryGrid.PlaceItem(
                inventoryItem,
                inventoryItem.anchorPoint.x,
                inventoryItem.anchorPoint.y
            );
        }
    }

    public void SetItem(InventoryItem item)
    {
        inventoryItem = item;

        if (image != null && inventoryItem != null)
        {
            image.sprite = inventoryItem.itemModel;
        }
    }
}
