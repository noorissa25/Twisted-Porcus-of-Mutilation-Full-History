using UnityEngine;

public class GridTransformGroup : MonoBehaviour
{
    [Header("Grid Sction")]
    [Min(1)]
    public int columns = 10;

    [Min(1)]
    public int rows = 6;

    [Header("Cell Settings")]
    public Vector2 cellSize = new Vector2(50f, 50f);

    public Vector2 spacing = new Vector2(4f, 4f);

    [Header("Grid Origin")]
    public Transform gridOrigin;

    // Calculate a cell's local UI position, moving right across columns and downward across rows
    public Vector3 GetCellPosition(int column, int row)
    {
        if (gridOrigin == null)
        {
            gridOrigin = GetComponent<RectTransform>();
        }

        if (gridOrigin == null)
        {
            Debug.LogError("GridTransformGroup requires a RectTransform.");
            return Vector2.zero;
        }

        if (column < 0 || column >= columns ||
            row < 0 || row >= rows)
        {
            Debug.LogWarning("Cell coordinates are outside the grid.");
            return Vector2.zero;
        }

        float totalWidth =
            columns * cellSize.x +
            (columns - 1) * spacing.x;

        float totalHeight =
            rows * cellSize.y +
            (rows - 1) * spacing.y;

        // Position of the center of the first cell.
        float startX =
            -totalWidth / 2f +
            cellSize.x / 2f;

        float startY =
            totalHeight / 2f -
            cellSize.y / 2f;

        float x =
            startX +
            column * (cellSize.x + spacing.x);

        float y =
            startY -
            row * (cellSize.y + spacing.y);

        return new Vector2(x, y);
    }
}