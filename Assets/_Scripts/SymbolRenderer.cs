using UnityEngine;

public class SymbolRenderer : MonoBehaviour
{
    [SerializeField] private Color colorX = new Color(0, 1, 0); // Xanh lá
    [SerializeField] private Color colorO = new Color(1, 0, 0); // Đỏ
    
    private const float SYMBOL_SIZE = 0.4f;
    private const float LINE_WIDTH = 0.07f;

    /// <summary>
    /// Vẽ ký hiệu X tại vị trí cell
    /// </summary>
    public void DrawX(Vector3 worldPosition)
    {
        float offset = SYMBOL_SIZE / 2f;
        
        // Đường 1: từ trái trên sang phải dưới
        DrawLine(
            worldPosition + new Vector3(-offset, offset, 0),
            worldPosition + new Vector3(offset, -offset, 0),
            colorX,
            LINE_WIDTH
        );

        // Đường 2: từ phải trên sang trái dưới
        DrawLine(
            worldPosition + new Vector3(offset, offset, 0),
            worldPosition + new Vector3(-offset, -offset, 0),
            colorX,
            LINE_WIDTH
        );
    }

    /// <summary>
    /// Vẽ ký hiệu O tại vị trí cell
    /// </summary>
    public void DrawO(Vector3 worldPosition)
    {
        float radius = SYMBOL_SIZE / 2f;
        int segments = 20;
        
        for (int i = 0; i < segments; i++)
        {
            float angle1 = (i / (float)segments) * 360f * Mathf.Deg2Rad;
            float angle2 = ((i + 1) / (float)segments) * 360f * Mathf.Deg2Rad;

            Vector3 pos1 = worldPosition + new Vector3(Mathf.Cos(angle1) * radius, Mathf.Sin(angle1) * radius, 0);
            Vector3 pos2 = worldPosition + new Vector3(Mathf.Cos(angle2) * radius, Mathf.Sin(angle2) * radius, 0);

            DrawLine(pos1, pos2, colorO, LINE_WIDTH);
        }
    }

    /// <summary>
    /// Vẽ đường từ startPos đến endPos
    /// </summary>
    private void DrawLine(Vector3 startPos, Vector3 endPos, Color color, float width)
    {
        GameObject lineObj = new GameObject("SymbolLine");
        lineObj.transform.SetParent(transform);
        lineObj.transform.localPosition = Vector3.zero;

        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = color;
        lr.endColor = color;
        lr.startWidth = width;
        lr.endWidth = width;
        lr.sortingOrder = 10;

        lr.SetPosition(0, startPos);
        lr.SetPosition(1, endPos);
    }
}
