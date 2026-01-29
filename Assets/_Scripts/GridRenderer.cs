using UnityEngine;
using UnityEngine.Tilemaps;

public class GridRenderer : MonoBehaviour
{
    private const int BOARD_SIZE = 19;
    private const float CELL_SIZE = 1f;
    private LineRenderer[] lineRenderers;

    private void Start()
    {
        DrawGridWithLineRenderers();
    }

    private void DrawGridWithLineRenderers()
    {
        // Tính số lượng đường cần vẽ: 20 dọc + 20 ngang = 40 đường
        int totalLines = (BOARD_SIZE + 1) * 2;
        lineRenderers = new LineRenderer[totalLines];

        int lineIndex = 0;

        // Vẽ đường dọc
        for (int x = 0; x <= BOARD_SIZE; x++)
        {
            GameObject lineObj = new GameObject($"Line_V_{x}");
            lineObj.transform.SetParent(transform);
            
            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = Color.gray;
            lr.endColor = Color.gray;
            lr.startWidth = 0.1f;
            lr.endWidth = 0.1f;

            Vector3 startPos = new Vector3(x * CELL_SIZE, 0, 0);
            Vector3 endPos = new Vector3(x * CELL_SIZE, BOARD_SIZE * CELL_SIZE, 0);
            
            lr.SetPosition(0, startPos);
            lr.SetPosition(1, endPos);

            lineRenderers[lineIndex++] = lr;
        }

        // Vẽ đường ngang
        for (int y = 0; y <= BOARD_SIZE; y++)
        {
            GameObject lineObj = new GameObject($"Line_H_{y}");
            lineObj.transform.SetParent(transform);
            
            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = Color.gray;
            lr.endColor = Color.gray;
            lr.startWidth = 0.1f;
            lr.endWidth = 0.1f;

            Vector3 startPos = new Vector3(0, y * CELL_SIZE, 0);
            Vector3 endPos = new Vector3(BOARD_SIZE * CELL_SIZE, y * CELL_SIZE, 0);
            
            lr.SetPosition(0, startPos);
            lr.SetPosition(1, endPos);

            lineRenderers[lineIndex++] = lr;
        }

        Debug.Log($"Drew {totalLines} grid lines");
    }
}