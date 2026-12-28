using UnityEngine;

public class EditorRegionLabel : MonoBehaviour
{
    [SerializeField] string label = "Region";
    [SerializeField] Vector2Int sizeInCells = new Vector2Int(8, 4);
    [SerializeField] Color color = new Color(0.25f, 0.85f, 1f, 0.95f);

    void OnDrawGizmos()
    {
        if (sizeInCells.x <= 0 || sizeInCells.y <= 0)
            return;

        Vector3 cell = Vector3.one;
        Grid grid = GetComponentInParent<Grid>();
        Vector3 origin = transform.position;

        if (grid != null)
        {
            cell = grid.cellSize;
            origin = grid.GetCellCenterWorld(grid.WorldToCell(origin));
            origin -= new Vector3(cell.x * 0.5f, cell.y * 0.5f, 0f);
        }

        Vector3 worldSize = new Vector3(
            sizeInCells.x * Mathf.Abs(cell.x),
            sizeInCells.y * Mathf.Abs(cell.y),
            0f);
        Vector3 center = origin + new Vector3(worldSize.x * 0.5f, worldSize.y * 0.5f, 0f);

        Color fill = color;
        fill.a = 0.08f;
        Gizmos.color = fill;
        Gizmos.DrawCube(center, worldSize);

        Gizmos.color = color;
        Gizmos.DrawWireCube(center, worldSize);

#if UNITY_EDITOR
        var style = new GUIStyle(UnityEditor.EditorStyles.boldLabel)
        {
            alignment = TextAnchor.UpperLeft,
            fontSize = 13
        };
        style.normal.textColor = color;
        UnityEditor.Handles.Label(origin + new Vector3(0.15f, worldSize.y - 0.05f, 0f), label, style);
#endif
    }
}
