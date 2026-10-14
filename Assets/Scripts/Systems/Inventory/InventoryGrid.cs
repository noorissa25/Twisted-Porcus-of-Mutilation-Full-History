using UnityEngine;

public class InventoryGrid : MonoBehaviour
{
    [Header("Grid Reference")]
    public GridTransformGroup gridTransformGroup;

    [Header("Cell References")]
    public InventoryCell[,] cells;

    [Header("Cell Prefab")]
    public InventoryCell cellPrefab; 

    private void Awake()
    {
        InitializeGrid();
    }

    private void Start()
    {
        InventoryItem shotgun =
            FindFirstObjectByType<InventoryItem>();

        if (shotgun != null)
        {
            Debug.Log("Found inventory item: " + shotgun.itemName);

            bool placed = PlaceItem(shotgun, 2, 1);

            Debug.Log("Shotgun placement result: " + placed);
        }
        else
        {
            Debug.LogWarning("No InventoryItem found in the scene.");
        }
    }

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

        Debug.Log(item.name + " placed at " + anchorColumn + ", " + anchorRow);

        return true; 
    }

    public void RemoveItem(InventoryItem item)
    {
       if(item == null)
       {
            return; 
       }

       for (int column = 0; column < gridTransformGroup.columns; column++)
        {
            for (int row = 0; row < gridTransformGroup.rows; row++)
            {
                if (cells[column, row] != null &&
                    cells[column, row].occupyingItem == null)
                {
                    cells[column, row].ClearCell();
                }
            }
        }
    }

}
