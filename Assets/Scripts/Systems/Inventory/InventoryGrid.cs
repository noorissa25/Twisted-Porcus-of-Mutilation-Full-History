using UnityEngine;
using UnityEngine.UI;

public class InventoryGrid : MonoBehaviour
{
    [Header("Grid Reference")]
    public GridTransformGroup gridTransformGroup;

    [Header("Cell References")]
    public InventoryCell[,] cells;

    [Header("Cell Prefab")]
    public InventoryCell cellPrefab;

    [Header("Item Display")]
    public Image shotgunImage;

    private void Awake()
    {
        InitializeGrid();
    }

    //private void Start()
    //{
    //    InventoryItem shotgun =
    //        FindFirstObjectByType<InventoryItem>();

    //    if (shotgun != null)
    //    {
    //        Debug.Log("Found inventory item: " + shotgun.itemName);

    //        bool placed = PlaceItem(shotgun, 2, 1);

    //        Debug.Log("Shotgun placement result: " + placed);
    //    }
    //    else
    //    {
    //        Debug.LogWarning("No InventoryItem found in the scene.");
    //    }
    //}

    private void InitializeGrid()
    {
        if(gridTransformGroup == null)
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
            Debug.LogError("Cell prefab requires an InventoryCell prefab.");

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
                InventoryCell newCell = Instantiate(cellPrefab, transform);

                newCell.SetCoordinates(column, row);

                newCell.transform.localPosition = gridTransformGroup.GetCellPosition(column, row);

                cells[column, row] = newCell;
            }
        }

        // Make sure the item image is render on top
        if (shotgunImage != null) 
        {
            shotgunImage.transform.SetAsLastSibling();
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

            // Check whether the cell exists. 
            if (!IsInsideGrid(column, row))
            {
                return false; 
            }

            // Check whether another item occupies it.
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
            Debug.Log("Cannot place " + item.itemName + " at " + anchorColumn + ", " + anchorRow);

            return false; 
        }

        Vector2Int[] rotatedCells = item.GetRotatedCells();

        foreach (Vector2Int cellOffset in rotatedCells)
        {
            int column = anchorColumn + cellOffset.x;
            int row = anchorRow + cellOffset.y;

            cells[column, row].SetOccupyingItem(item);
        }

        item.anchorPoint = new Vector2Int(anchorColumn, anchorRow);

        if (shotgunImage != null) 
        {
            shotgunImage.gameObject.SetActive(true);
            
            SizeItemImage(item, shotgunImage);
            PositionItemImage(item, shotgunImage);
        }

        Debug.Log(item.name + " placed at " + anchorColumn + ", " + anchorRow);

        return true; 
    }

    public void RemoveItem(InventoryItem item)
    {
        if (item == null)
        {
            return;
        }

        for (int column = 0; column < gridTransformGroup.columns; column++)
        {
            for (int row = 0; row < gridTransformGroup.rows; row++)
            {
                if (cells[column, row] != null &&
                    cells[column, row].occupyingItem == item)
                {
                    cells[column, row].ClearCell();
                }
            }
        }
    }

    private void PositionItemImage(
    InventoryItem item,
    Image image)
    {
        if (item == null || image == null)
        {
            return;
        }

        RectTransform imageRect =
            image.GetComponent<RectTransform>();

        if (imageRect == null)
        {
            return;
        }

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

        int centerX =
            (minX + maxX) / 2;

        int centerY =
            (minY + maxY) / 2;

        Vector3 anchorPosition =
            gridTransformGroup.GetCellPosition(
                item.anchorPoint.x,
                item.anchorPoint.y
            );

        Vector3 centerOffset =
            gridTransformGroup.GetCellPosition(
                item.anchorPoint.x + centerX,
                item.anchorPoint.y + centerY
            ) - anchorPosition;

        imageRect.localPosition =
            anchorPosition + centerOffset;

        imageRect.localRotation =
            Quaternion.Euler(
                0f,
                0f,
                -90f * item.rotation
            );
    }

    private void SizeItemImage(InventoryItem item, Image image)
    {
        if (item == null || image == null)
        {
            return;
        }

        RectTransform imageRect = image.GetComponent<RectTransform>();

        if (imageRect == null)
        {
            return;
        }

        Vector2Int[] rotatedCells = item.GetRotatedCells();

        if(rotatedCells.Length == 0)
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

        int widthInCells = maxX - minX + 1;
        int heightInCells = maxY - minY + 1;

        float width =
            widthInCells * gridTransformGroup.cellSize.x +
            (widthInCells - 1) * gridTransformGroup.spacing.x;

        float height =
            heightInCells * gridTransformGroup.cellSize.y +
            (heightInCells - 1) * gridTransformGroup.spacing.y;

        imageRect.sizeDelta =
            new Vector2(width, height);
    }

    public Vector2Int GetClosestCellFromUIPosition(
    Vector2 screenPosition,
    InventoryItem item)
    {
        RectTransform gridRect = GetComponent<RectTransform>();

        if (gridRect == null)
        {
            Debug.LogWarning("InventoryGrid requires a RectTransform.");
            return Vector2Int.zero;
        }

        if (item == null)
        {
            return Vector2Int.zero;
        }

        // Convert the mouse position from screen space
        // into the InventoryGrid's local UI space.
        Vector2 localMousePosition;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            gridRect,
            screenPosition,
            null,
            out localMousePosition))
        {
            return Vector2Int.zero;
        }

        Vector2Int[] rotatedCells = item.GetRotatedCells();

        if (rotatedCells.Length == 0)
        {
            return Vector2Int.zero;
        }

        // Find the footprint bounds.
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

        Vector2Int bestAnchor = Vector2Int.zero;
        float closestDistance = float.MaxValue;

        // Test every possible anchor position.
        for (int column = 0;
             column < gridTransformGroup.columns;
             column++)
        {
            for (int row = 0;
                 row < gridTransformGroup.rows;
                 row++)
            {
                // Don't consider positions where the item cannot fit.
                if (!CanPlaceItem(item, column, row))
                {
                    continue;
                }

                Vector3 anchorPosition =
                    gridTransformGroup.GetCellPosition(column, row);

                Vector3 centerPosition =
                    gridTransformGroup.GetCellPosition(
                        column + centerX,
                        row + centerY
                    );

                Vector2 itemCenter = new Vector2(
                    centerPosition.x,
                    centerPosition.y
                );

                float distance =
                    Vector2.Distance(
                        localMousePosition,
                        itemCenter
                    );

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    bestAnchor = new Vector2Int(column, row);
                }
            }
        }

        return bestAnchor;
    }
}
