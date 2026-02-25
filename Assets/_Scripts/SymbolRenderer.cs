using UnityEngine;

public class SymbolRenderer : MonoBehaviour
{
    [System.Serializable]
    public class SymbolColors
    {
        [SerializeField] public Color colorX = new Color(0.2f, 1, 0.2f); // Xanh lá sáng hơn
        [SerializeField] public Color colorO = new Color(1, 0.3f, 0.3f); // Đỏ sáng hơn
        [SerializeField] public Color highlightColor = new Color(1, 1, 1); // Trắng cho highlight
        [SerializeField] public Color outlineColor = new Color(0, 0, 0); // Đen cho viền
    }

    [SerializeField] private SymbolColors symbolColors = new SymbolColors();
    
    private const float SYMBOL_SIZE = 0.6f;
    private const float LINE_WIDTH = 0.08f;
    private const float OUTLINE_WIDTH = 0.12f; // Viền đen dày hơn LINE_WIDTH
    private const float HIGHLIGHT_WIDTH = 0.15f;
    
    private GameObject highlightContainer; // Container for highlight objects
    private LineRenderer[] highlightRenderers;
    private Coroutine highlightCoroutine;
    
    // Lưu các hàng 4 quân đã highlight (bằng vị trí quân đầu tiên và cuối cùng)
    private System.Collections.Generic.HashSet<(Vector3, Vector3)> alreadyHighlightedLines = new System.Collections.Generic.HashSet<(Vector3, Vector3)>();
    
    // Lưu tất cả các LineRenderer hiện tại để tích lũy
    private System.Collections.Generic.List<LineRenderer> allHighlightRenderers = new System.Collections.Generic.List<LineRenderer>();
    
    /// <summary>
    /// Vẽ ký hiệu X tại vị trí cell
    /// </summary>
    public void DrawX(Vector3 worldPosition)
    {
        float offset = SYMBOL_SIZE / 2f;
        
        // Vẽ viền đen trước (nằm dưới)
        DrawLine(
            worldPosition + new Vector3(-offset, offset, 0),
            worldPosition + new Vector3(offset, -offset, 0),
            symbolColors.outlineColor,
            OUTLINE_WIDTH
        );

        DrawLine(
            worldPosition + new Vector3(offset, offset, 0),
            worldPosition + new Vector3(-offset, -offset, 0),
            symbolColors.outlineColor,
            OUTLINE_WIDTH
        );
        
        // Đường 1: từ trái trên sang phải dưới (màu X)
        DrawLine(
            worldPosition + new Vector3(-offset, offset, 0),
            worldPosition + new Vector3(offset, -offset, 0),
            symbolColors.colorX,
            LINE_WIDTH
        );

        // Đường 2: từ phải trên sang trái dưới (màu X)
        DrawLine(
            worldPosition + new Vector3(offset, offset, 0),
            worldPosition + new Vector3(-offset, -offset, 0),
            symbolColors.colorX,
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
        
        // Vẽ viền đen trước (nằm dưới)
        for (int i = 0; i < segments; i++)
        {
            float angle1 = (i / (float)segments) * 360f * Mathf.Deg2Rad;
            float angle2 = ((i + 1) / (float)segments) * 360f * Mathf.Deg2Rad;

            Vector3 pos1 = worldPosition + new Vector3(Mathf.Cos(angle1) * radius, Mathf.Sin(angle1) * radius, 0);
            Vector3 pos2 = worldPosition + new Vector3(Mathf.Cos(angle2) * radius, Mathf.Sin(angle2) * radius, 0);

            DrawLine(pos1, pos2, symbolColors.outlineColor, OUTLINE_WIDTH);
        }
        
        // Vẽ vòng tròn O (màu O)
        for (int i = 0; i < segments; i++)
        {
            float angle1 = (i / (float)segments) * 360f * Mathf.Deg2Rad;
            float angle2 = ((i + 1) / (float)segments) * 360f * Mathf.Deg2Rad;

            Vector3 pos1 = worldPosition + new Vector3(Mathf.Cos(angle1) * radius, Mathf.Sin(angle1) * radius, 0);
            Vector3 pos2 = worldPosition + new Vector3(Mathf.Cos(angle2) * radius, Mathf.Sin(angle2) * radius, 0);

            DrawLine(pos1, pos2, symbolColors.colorO, LINE_WIDTH);
        }
    }

    /// <summary>
    /// Hiệu ứng highlight cho 4 quân cờ bằng cách vẽ vòng tròn sáng xung quanh chúng
    /// </summary>
    public void HighlightSymbols(Vector3[] positions)
    {
        if (positions == null || positions.Length < 4) return;

        // Tạo key duy nhất cho hàng này dựa vào điểm đầu và điểm cuối
        var lineKey = (positions[0], positions[positions.Length - 1]);

        // Kiểm tra xem hàng này đã highlight chưa
        if (alreadyHighlightedLines.Contains(lineKey))
        {
            Debug.Log("[SymbolRenderer] This line has already been highlighted, skipping");
            return;
        }

        // Đánh dấu hàng này đã highlight
        alreadyHighlightedLines.Add(lineKey);

        // Dừng coroutine cũ nếu đang chạy
        if (highlightCoroutine != null)
        {
            StopCoroutine(highlightCoroutine);
            highlightCoroutine = null;
        }

        // Thêm LineRenderer mới cho hàng này
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject lineObj = new GameObject($"Highlight_{alreadyHighlightedLines.Count}_{i}");
            lineObj.transform.SetParent(transform);
            lineObj.transform.localPosition = Vector3.zero;

            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = symbolColors.highlightColor;
            lr.endColor = symbolColors.highlightColor;
            lr.startWidth = HIGHLIGHT_WIDTH;
            lr.endWidth = HIGHLIGHT_WIDTH;
            lr.sortingOrder = 5;
            lr.positionCount = 0; // Will be set in loop

            allHighlightRenderers.Add(lr); // Thêm vào list tích lũy

            // Vẽ vòng tròn xung quanh quân cờ
            float radius = SYMBOL_SIZE / 2f + HIGHLIGHT_WIDTH / 2f;
            int segments = 20;
            lr.positionCount = segments + 1;
            
            for (int j = 0; j <= segments; j++)
            {
                float angle = (j / (float)segments) * 360f * Mathf.Deg2Rad;
                Vector3 offset = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0);
                lr.SetPosition(j, positions[i] + offset);
            }
        }

        // Luôn bắt đầu coroutine mới để đảm bảo animation chạy cho tất cả highlights
        highlightCoroutine = StartCoroutine(BlinkHighlight());

        Debug.Log($"[SymbolRenderer] Highlighted {positions.Length} symbols. Total highlight renderers: {allHighlightRenderers.Count}");
    }

    private System.Collections.IEnumerator BlinkHighlight()
    {
        float blinkDuration = 3f; // Blink trong 3 giây
        float blinkSpeed = 0.3f; // Tốc độ blink
        float elapsed = 0f;

        while (elapsed < blinkDuration && allHighlightRenderers.Count > 0)
        {
            float alpha = Mathf.Abs(Mathf.Sin(elapsed * Mathf.PI / blinkSpeed)) * 0.8f + 0.2f;

            foreach (var lr in allHighlightRenderers)
            {
                if (lr != null && lr.gameObject != null)
                {
                    Color color = symbolColors.highlightColor;
                    color.a = alpha;
                    lr.startColor = color;
                    lr.endColor = color;
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Xóa highlight sau khi animation kết thúc (nếu vẫn tồn tại)
        foreach (var lr in allHighlightRenderers)
        {
            if (lr != null && lr.gameObject != null)
            {
                Destroy(lr.gameObject);
            }
        }
        allHighlightRenderers.Clear();
        highlightCoroutine = null; // Reset coroutine reference
    }

    /// <summary>
    /// Xóa highlight nếu có
    /// </summary>
    public void ClearHighlight()
    {
        if (highlightCoroutine != null)
        {
            StopCoroutine(highlightCoroutine);
            highlightCoroutine = null;
        }

        foreach (var lr in allHighlightRenderers)
        {
            if (lr != null && lr.gameObject != null)
            {
                Destroy(lr.gameObject);
            }
        }
        allHighlightRenderers.Clear();
    }

    /// <summary>
    /// Reset lại history các hàng đã highlight (gọi khi game kết thúc hoặc board reset)
    /// </summary>
    public void ResetHighlightHistory()
    {
        alreadyHighlightedLines.Clear();
        ClearHighlight();
        Debug.Log("[SymbolRenderer] Highlight history cleared");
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
        // Viền đen (outline) phải nằm dưới ký hiệu
        lr.sortingOrder = color == symbolColors.outlineColor ? 8 : 10;

        lr.SetPosition(0, startPos);
        lr.SetPosition(1, endPos);
    }
}
