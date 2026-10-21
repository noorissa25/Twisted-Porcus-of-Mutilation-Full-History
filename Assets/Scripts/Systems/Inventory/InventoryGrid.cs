using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryGrid : MonoBehaviour
{
    [Header("Grid Reference")]
    public GridTransformGroup gridTransformGroup;

    [Header("Cell References")]
    public InventoryCell[,] cells;

    [SerializeField] private RectTransform cellContainer;

    [Header("Cell Prefab")]
    public InventoryCell cellPrefab;

    [Header("Item UI")]
    public InventoryItemUI itemUIPrefab;
    public RectTransform itemUIContainer;

    private Dictionary<InventoryItem, InventoryItemUI> itemUIInstances =
    new Dictionary<InventoryItem, InventoryItemUI>();

    private void Awake()
    {
        InitializeGrid();
    }

    private void Start()
    {
        // Temporary test code can be removed now that
        // items will be added through pickups.
    }

    private void InitializeGrid()
    {
        if (gridTransformGroup == null)
        {
            gridTransformGroup = GetComponent<GridTransformGroup>();
        }

        if (gridTransformGroup == null)
        {
            Debug.LogError("InventoryGrid requires a GridTransformGroup.");
            return;
        }

        if (cellPrefab == null)
        {
            Debug.LogError("InventoryGrid requires an InventoryCell prefab.");
            return;
        }

        cells = new InventoryCell[
            gridTransformGroup.columns,
            gridTransformGroup.rows
        ];

        for (int column = 0; column < gridTransformGroup.columns; column++)
        {
            for (int row = 0; row < gridTransformGroup.rows; row++)
            {
                InventoryCell newCell =
                    Instantiate(
                        cellPrefab,
                        cellContainer
                    );

                newCell.SetCoordinates(column, row);

                newCell.transform.localPosition =
                    gridTransformGroup.GetCellPosition(column, row);

                cells[column, row] = newCell;
            }
        }

        if (itemUIContainer != null)
        {
            itemUIContainer.SetAsLastSibling();
        }

        Debug.Log(
            "Inventory grid initialized: " +
            gridTransformGroup.columns + " x " +
            gridTransformGroup.rows
        );
    }

    public bool IsInsideGrid(int column, int row)
    {
        if (gridTransformGroup == null)
        {
            return false;
        }

        return column >= 0 &&
               column < gridTransformGroup.columns &&
               row >= 0 &&
               row < gridTransformGroup.rows;
    }

    public bool CanPlaceItem(
        InventoryItem item,
        int anchorColumn,
        int anchorRow)
    {
        if (item == null)
        {
            Debug.LogWarning("Cannot place a null inventory item.");
            return false;
        }

        Vector2Int[] rotatedCells = item.GetRotatedCells();

        foreach (Vector2Int cellOffset in rotatedCells)
        {
            int column = anchorColumn + cellOffset.x;
            int row = anchorRow + cellOffset.y;

            if (!IsInsideGrid(column, row))
            {
                return false;
            }

            if (cells[column, row].IsOccupied)
            {
                return false;
            }
        }

        return true;
    }

    public bool PlaceItem(
        InventoryItem item,
        int anchorColumn,
        int anchorRow)
    {
        if (!CanPlaceItem(
            item,
            anchorColumn,
            anchorRow))
        {
            Debug.Log(
                "Cannot place " +
                item.itemName +
                " at " +
                anchorColumn +
                ", " +
                anchorRow
            );

            return false;
        }

        Vector2Int[] rotatedCells =
            item.GetRotatedCells();

        foreach (Vector2Int cellOffset in rotatedCells)
        {
            int column =
                anchorColumn + cellOffset.x;

            int row =
                anchorRow + cellOffset.y;

            cells[column, row]
                .SetOccupyingItem(item);
        }

        item.anchorPoint =
            new Vector2Int(
                anchorColumn,
                anchorRow
            );

        // Create the UI icon if this item does not
        // already have one.
        if (!itemUIInstances.TryGetValue(
            item,
            out InventoryItemUI itemUI))
        {
            CreateItemUI(item);
        }
        else
        {
            UpdateItemUI(itemUI, item);
        }

        Debug.Log(
            item.itemName +
            " placed at " +
            anchorColumn +
            ", " +
            anchorRow
        );

        return true;
    }

    private void CreateItemUI(InventoryItem item)
    {
        if (itemUIPrefab == null)
        {
            Debug.LogError(
                "InventoryGrid is missing the Item UI Prefab."
            );

            return;
        }

        if (itemUIContainer == null)
        {
            Debug.LogError(
                "InventoryGrid is missing the Item UI Container."
            );

            return;
        }

        InventoryItemUI newItemUI =
            Instantiate(
                itemUIPrefab,
                itemUIContainer
            );

        newItemUI.inventoryGrid = this;
        newItemUI.inventoryItem = item;

        Image itemImage =
            newItemUI.GetComponent<Image>();

        if (itemImage != null)
        {
            itemImage.sprite = item.itemModel;
            itemImage.preserveAspect = true;
        }

        UpdateItemUI(newItemUI, item);
        itemUIInstances[item] = newItemUI;


    }

    private void UpdateItemUI(
        InventoryItemUI itemUI,
        InventoryItem item)
    {
        if (itemUI == null || item == null)
        {
            return;
        }

        RectTransform imageRect =
            itemUI.GetComponent<RectTransform>();

        if (imageRect == null)
        {
            return;
        }

        SizeItemUI(item, imageRect);
        PositionItemUI(item, imageRect);

        imageRect.localRotation =
            Quaternion.Euler(
                0f,
                0f,
                -90f * item.rotation
            );
    }

    private void PositionItemUI(
        InventoryItem item,
        RectTransform imageRect)
    {
        Vector2Int[] rotatedCells =
            item.GetRotatedCells();

        if (rotatedCells.Length == 0)
        {
            return;
        }

        int minX = rotatedCells[0].x;
        int maxX = rotatedCells[0].x;

        int minY = rotatedCells[0].y;
        int maxY = rotatedCells[0].y;

        foreach (Vector2Int cell in rotatedCells)
        {
            minX = Mathf.Min(minX, cell.x);
            maxX = Mathf.Max(maxX, cell.x);

            minY = Mathf.Min(minY, cell.y);
            maxY = Mathf.Max(maxY, cell.y);
        }

        int centerX = (minX + maxX) / 2;
        int centerY = (minY + maxY) / 2;

        Vector3 anchorPosition =
            gridTransformGroup.GetCellPosition(
                item.anchorPoint.x,
                item.anchorPoint.y
            );

        Vector3 centerPosition =
            gridTransformGroup.GetCellPosition(
                item.anchorPoint.x + centerX,
                item.anchorPoint.y + centerY
            );

        Vector3 offset = centerPosition - anchorPosition;

        imageRect.localPosition =
            anchorPosition + offset;
    }

    private void SizeItemUI(
        InventoryItem item,
        RectTransform imageRect)
    {
        Vector2Int[] rotatedCells =
            item.GetRotatedCells();

        if (rotatedCells.Length == 0)
        {
            return;
        }

        int minX = rotatedCells[0].x;
        int maxX = rotatedCells[0].x;

        int minY = rotatedCells[0].y;
        int maxY = rotatedCells[0].y;

        foreach (Vector2Int cell in rotatedCells)
        {
            minX = Mathf.Min(minX, cell.x);
            maxX = Mathf.Max(maxX, cell.x);

            minY = Mathf.Min(minY, cell.y);
            maxY = Mathf.Max(maxY, cell.y);
        }

        int widthInCells =
            maxX - minX + 1;

        int heightInCells =
            maxY - minY + 1;

        float width =
            widthInCells *
            gridTransformGroup.cellSize.x +
            (widthInCells - 1) *
            gridTransformGroup.spacing.x;

        float height =
            heightInCells *
            gridTransformGroup.cellSize.y +
            (heightInCells - 1) *
            gridTransformGroup.spacing.y;

        imageRect.sizeDelta =
            new Vector2(width, height);
    }

    public void RemoveItem(InventoryItem item)
    {
        if (item == null)
        {
            return;
        }

        for (int column = 0;
             column < gridTransformGroup.columns;
             column++)
        {
            for (int row = 0;
                 row < gridTransformGroup.rows;
                 row++)
            {
                if (cells[column, row] != null &&
                    cells[column, row].occupyingItem == item)
                {
                    cells[column, row].ClearCell();
                }
            }
        }
    }

    public Vector2Int GetClosestCellFromUIPosition(Vector2 screenPosition, InventoryItem item)
    {
        if (item == null)
        {
            return new Vector2Int(0, 0);
        }

        RectTransform gridRect =
            GetComponent<RectTransform>();

        if (gridRect == null)
        {
            return new Vector2Int(0, 0);
        }

        // Convert the mouse's screen position
        // into the InventoryGrid's local UI space.
        Vector2 localMousePosition;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            gridRect,
            screenPosition,
            null,
            out localMousePosition))
        {
            return new Vector2Int(0, 0);
        }

        Vector2Int[] rotatedCells =
            item.GetRotatedCells();

        if (rotatedCells.Length == 0)
        {
            return new Vector2Int(0, 0);
        }

        // Find the center of the item's footprint.
        int minX = rotatedCells[0].x;
        int maxX = rotatedCells[0].x;

        int minY = rotatedCells[0].y;
        int maxY = rotatedCells[0].y;

        foreach (Vector2Int cell in rotatedCells)
        {
            minX = Mathf.Min(minX, cell.x);
            maxX = Mathf.Max(maxX, cell.x);

            minY = Mathf.Min(minY, cell.y);
            maxY = Mathf.Max(maxY, cell.y);
        }

        int centerX = (minX + maxX) / 2;
        int centerY = (minY + maxY) / 2;

        // The mouse represents the CENTER of the item,
        // so determine where the anchor should be.
        Vector3 centerOffset =
            gridTransformGroup.GetCellPosition(
                centerX,
                centerY
            ) -
            gridTransformGroup.GetCellPosition(
                0,
                0
            );

        Vector2 desiredAnchorPosition =
            localMousePosition -
            new Vector2(
                centerOffset.x,
                centerOffset.y
            );

        Vector2Int closestCell = new Vector2Int(0, 0);
        float closestDistance = float.MaxValue;

        for (int column = 0;
             column < gridTransformGroup.columns;
             column++)
        {
            for (int row = 0;
                 row < gridTransformGroup.rows;
                 row++)
            {
                Vector3 cellPosition =
                    gridTransformGroup.GetCellPosition(
                        column,
                        row
                    );

                float distance =
                    Vector2.Distance(
                        desiredAnchorPosition,
                        new Vector2(
                            cellPosition.x,
                            cellPosition.y
                        )
                    );

                if (distance < closestDistance)
                {
                    closestDistance = distance;

                    closestCell =
                        new Vector2Int(
                            column,
                            row
                        );
                }
            }
        }

        return closestCell;
    }
}