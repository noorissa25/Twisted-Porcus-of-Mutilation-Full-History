using UnityEngine;

public class InventoryItem : MonoBehaviour
{
    [Header("Item Information")]
    public string itemName;

    [Header("3D Model")]
    public GameObject itemModel;

    [Header("Grid Footprint")]
    public Vector2Int[] occupiedCells;

    [Header("Anchor Point")]
    public Vector2Int anchorPoint;

    [Header("Rotation")]
    [Range(0, 3)]
    public int rotation = 0;

    public Vector2Int[] GetRotatedCells()
    {
        if (occupiedCells == null || occupiedCells.Length == 0)
        {
            return new Vector2Int[0];
        }

        Vector2Int[] rotatedCells = new Vector2Int[occupiedCells.Length];

        for (int i = 0; i < occupiedCells.Length; i++)
        {
            Vector2Int cell = occupiedCells[i];

            switch (rotation)
            {
                case 0:
                    rotatedCells[i] = cell;
                    break;

                case 1:
                    rotatedCells[i] = new Vector2Int(-cell.y, cell.x);
                    break;

                case 2:
                    rotatedCells[i] = new Vector2Int(-cell.x, -cell.y);
                    break;

                case 3:
                    rotatedCells[i] = new Vector2Int(cell.y, -cell.x);
                    break;
            }
        }

        return rotatedCells;
    }

    public void RotateClockwise()
    {
        rotation++;

        if (rotation >= 4)
        {
            rotation = 0;
        }
    }

    public void SetRotation(int newRotation)
    {
        rotation = newRotation % 4;

        if (rotation < 0)
        {
            rotation += 4;
        }
    }
}
