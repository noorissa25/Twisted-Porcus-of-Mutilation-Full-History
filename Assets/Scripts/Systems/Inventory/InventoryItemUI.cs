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
    private Canvas canvas;

    private Vector2 originalPosition;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if(inventoryGrid == null && inventoryItem == null)
        {
            Debug.LogWarning("InventoryItemUI is missing references.");
            return;
        }

        originalPosition = rectTransform.anchoredPosition;

        // Temporarily remove the item from its old cells. 
        inventoryGrid.RemoveItem(inventoryItem);

        // Make sure the image appears above the grid while dragging.
        rectTransform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(canvas == null)
        {
            return; 
        }    

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();

        Vector2 localPoint; 

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, 
            eventData.position, 
            eventData.pressEventCamera,
            out localPoint))
        {
            rectTransform.anchoredPosition = localPoint;
        }
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        if (inventoryGrid == null && inventoryItem == null)
        {
            return;
        }

        // Find the closest grid position.
        Vector2Int closestCell = inventoryGrid.GetClosestCellFromUIPosition(
            rectTransform.position
            );

        bool placed = inventoryGrid.PlaceItem(
            inventoryItem,
            closestCell.x,
            closestCell.y);

        if (!placed)
        {
            // Return to the previous position if placement failed.
            rectTransform.anchoredPosition = originalPosition;

            // Restore the item to its previous location.
            inventoryGrid.PlaceItem(
                inventoryItem,
                inventoryItem.anchorPoint.x,
                inventoryItem.anchorPoint.y
            );
        }
    }
}
