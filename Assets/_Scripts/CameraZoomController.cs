using UnityEngine;

public class CameraZoomController : MonoBehaviour
{
    private Camera mainCamera;
    
    [SerializeField] private float minZoom = 5f;      // Zoom out t?i ?a
    [SerializeField] private float maxZoom = 15f;     // Zoom in t?i ?a
    [SerializeField] private float zoomSpeed = 2f;    // T?c ?? zoom
    [SerializeField] private float panSpeed = 0.1f;   // T?c ?? di chuy?n camera
    
    private float currentZoom;
    private Vector3 dragStart;
    private bool isPanning = false;

    private void Start()
    {
        mainCamera = Camera.main;
        currentZoom = mainCamera.orthographicSize;
        
        // Clamped initial zoom
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        mainCamera.orthographicSize = currentZoom;
    }

    private void Update()
    {
        HandleMouseScroll();
        HandlePanning();
    }

    /// <summary>
    /// X? lý zoom b?ng chu?t scroll ho?c +/- keys
    /// </summary>
    private void HandleMouseScroll()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        
        // Cu?n chu?t
        if (scroll != 0f)
        {
            currentZoom -= scroll * zoomSpeed;
        }
        
        // Phím + / -
        if (Input.GetKey(KeyCode.Plus) || Input.GetKey(KeyCode.Equals))
        {
            currentZoom -= zoomSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.Minus))
        {
            currentZoom += zoomSpeed * Time.deltaTime;
        }
        
        // Gi? zoom trong gi?i h?n
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        mainCamera.orthographicSize = currentZoom;
    }

    /// <summary>
    /// X? lý di chuy?n camera b?ng chu?t ph?i kéo
    /// </summary>
    private void HandlePanning()
    {
        // B?t ??u kéo khi nh?n chu?t ph?i
        if (Input.GetMouseButtonDown(1))
        {
            isPanning = true;
            dragStart = Input.mousePosition;
        }

        // K?t thúc kéo
        if (Input.GetMouseButtonUp(1))
        {
            isPanning = false;
        }

        // Kéo camera
        if (isPanning)
        {
            Vector3 currentMousePos = Input.mousePosition;
            Vector3 delta = currentMousePos - dragStart;
            
            // Chuy?n pixel delta thành world space movement
            Vector3 movement = new Vector3(-delta.x, -delta.y, 0) * panSpeed * (currentZoom / 10f);
            
            transform.position += movement;
            dragStart = currentMousePos;
        }
    }

    /// <summary>
    /// Reset camera v? v? trí ban ??u
    /// </summary>
    public void ResetCamera()
    {
        transform.position = new Vector3(9.5f, 9.5f, -10f);
        currentZoom = (minZoom + maxZoom) / 2f;
        mainCamera.orthographicSize = currentZoom;
    }

    /// <summary>
    /// Zoom ??n v? trí c? th?
    /// </summary>
    public void ZoomToPosition(Vector3 worldPos, float targetZoom)
    {
        transform.position = new Vector3(worldPos.x, worldPos.y, -10f);
        currentZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        mainCamera.orthographicSize = currentZoom;
    }
}
