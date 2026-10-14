using UnityEngine;

public class InventoryCell : MonoBehaviour
{
    [Header("Cell Coordinates")]
    public int column;
    public int row;

    [Header("Occupancy")]
    public InventoryItem occupyingItem;

    public bool IsOccupied
    {
        get { return occupyingItem != null; }
    }

    public void SetCoordinates(int newColumn, int newRow)
    {
        column = newColumn;
        row = newRow;
    }

    public void SetOccupyingItem(InventoryItem item) 
    {
        occupyingItem = item;
    }

    public void ClearCell()
    {
        occupyingItem = null;
    }
}
