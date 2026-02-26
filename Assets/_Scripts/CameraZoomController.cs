using UnityEngine;

public class CameraZoomController : MonoBehaviour
{
    private Camera mainCamera;
    
    [SerializeField] private float minZoom = 5f;      // Zoom out tối đa
    [SerializeField] private float maxZoom = 15f;     // Zoom in tối đa
    [SerializeField] private float zoomSpeed = 2f;    // Tốc độ zoom
    [SerializeField] private float panSpeed = 0.1f;   // Tốc độ di chuyển camera
    [SerializeField] private float panBoundary = 2f;  // Giới hạn di chuyển (từ tâm bàn cờ)
    
    private float currentZoom;
    private Vector3 dragStart;
    private bool isPanning = false;
    private Vector3 cameraBoundMin;
    private Vector3 cameraBoundMax;

    private void Start()
    {
        mainCamera = Camera.main;
        currentZoom = mainCamera.orthographicSize;
        
        // Clamped initial zoom
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        mainCamera.orthographicSize = currentZoom;
        
        // Tính giới hạn camera (bàn cờ 19x19, tâm ở 9.5, 9.5)
        cameraBoundMin = new Vector3(9.5f - panBoundary, 9.5f - panBoundary, -10f);
        cameraBoundMax = new Vector3(9.5f + panBoundary, 9.5f + panBoundary, -10f);
    }

    private void Update()
    {
        HandleMouseScroll();
        HandlePanning();
        HandleTouchZoom();
    }

    /// <summary>
    /// Xử lý zoom bằng chuột scroll hoặc +/- keys
    /// </summary>
    private void HandleMouseScroll()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        
        // Cuộn chuột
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
        
        // Giới hạn zoom
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        mainCamera.orthographicSize = currentZoom;
    }

    /// <summary>
    /// Xử lý touch zoom (pinch to zoom trên điện thoại)
    /// </summary>
    private void HandleTouchZoom()
    {
        if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);
            
            // Tính khoảng cách giữa 2 ngón tay ở frame hiện tại
            float currentDistance = Vector2.Distance(touch0.position, touch1.position);
            
            // Tính khoảng cách ở frame trước
            Vector2 touch0PrevPos = touch0.position - touch0.deltaPosition;
            Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;
            float prevDistance = Vector2.Distance(touch0PrevPos, touch1PrevPos);
            
            // Tính delta distance
            float distanceDelta = prevDistance - currentDistance;
            
            // Zoom dựa trên delta distance
            currentZoom += distanceDelta * zoomSpeed * 0.01f;
            
            // Giới hạn zoom
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            mainCamera.orthographicSize = currentZoom;
            
            // Ngăn pan khi đang zoom
            isPanning = false;
        }
    }

    /// <summary>
    /// Xử lý di chuyển camera bằng chuột phải kéo (desktop) hoặc 1 ngón tay kéo (mobile)
    /// </summary>
    private void HandlePanning()
    {
        // Desktop: chuột phải
        if (Input.GetMouseButtonDown(1))
        {
            isPanning = true;
            dragStart = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1))
        {
            isPanning = false;
        }

        // Mobile: 1 ngón tay kéo (chỉ khi không phải touch zoom)
        if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 movement = new Vector3(-touch.deltaPosition.x, -touch.deltaPosition.y, 0) * panSpeed * (currentZoom / 10f);
            
            Vector3 newPosition = transform.position + movement;
            newPosition = ClampCameraPosition(newPosition);
            transform.position = newPosition;
        }

        // Desktop panning
        if (isPanning)
        {
            Vector3 currentMousePos = Input.mousePosition;
            Vector3 delta = currentMousePos - dragStart;
            
            // Chuyển pixel delta thành world space movement
            Vector3 movement = new Vector3(-delta.x, -delta.y, 0) * panSpeed * (currentZoom / 10f);
            
            Vector3 newPosition = transform.position + movement;
            newPosition = ClampCameraPosition(newPosition);
            transform.position = newPosition;
            
            dragStart = currentMousePos;
        }
    }

    /// <summary>
    /// Giới hạn vị trí camera để tránh kéo mất bàn cờ
    /// </summary>
    private Vector3 ClampCameraPosition(Vector3 position)
    {
        // Giới hạn X
        position.x = Mathf.Clamp(position.x, cameraBoundMin.x, cameraBoundMax.x);
        
        // Giới hạn Y
        position.y = Mathf.Clamp(position.y, cameraBoundMin.y, cameraBoundMax.y);
        
        // Z luôn là -10 (camera position)
        position.z = -10f;
        
        return position;
    }

    /// <summary>
    /// Reset camera về vị trí ban đầu
    /// </summary>
    public void ResetCamera()
    {
        transform.position = new Vector3(9.5f, 9.5f, -10f);
        currentZoom = (minZoom + maxZoom) / 2f;
        mainCamera.orthographicSize = currentZoom;
    }

    /// <summary>
    /// Zoom đến vị trí cụ thể
    /// </summary>
    public void ZoomToPosition(Vector3 worldPos, float targetZoom)
    {
        Vector3 newPosition = new Vector3(worldPos.x, worldPos.y, -10f);
        newPosition = ClampCameraPosition(newPosition);
        transform.position = newPosition;
        currentZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        mainCamera.orthographicSize = currentZoom;
    }
}
