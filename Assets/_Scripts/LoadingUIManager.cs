using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Fusion;

public class LoadingUIManager : MonoBehaviour
{
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Image loadingIcon; // Icon xoay vòng
    [SerializeField] private TextMeshProUGUI loadingText; // "Đang tạo phòng..." hoặc "Đang vào phòng..."
    [SerializeField] private Button backLoadingButton; // Nút thoát khỏi loading
    
    private float rotationSpeed = 360f; // Độ xoay mỗi giây
    private bool isLoading = false;
    private NetworkRunner currentNetworkRunner;

    private void Start()
    {
        // Gắn listener cho nút back
        if (backLoadingButton != null)
        {
            backLoadingButton.onClick.AddListener(OnBackLoading);
        }
        else
        {
            Debug.LogWarning("[LoadingUIManager] backLoadingButton is not assigned in Inspector!");
        }
    }

    private void Update()
    {
        if (isLoading && loadingIcon != null)
        {
            // Xoay icon liên tục
            loadingIcon.transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// Hiển thị loading panel khi tạo phòng hoặc vào phòng
    /// </summary>
    public void ShowLoading(bool isHost)
    {
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
            isLoading = true;
            
            Debug.Log("[LoadingUIManager] Loading panel shown - " + (isHost ? "Creating room" : "Joining room"));
        }
        else
        {
            Debug.LogWarning("[LoadingUIManager] loadingPanel is not assigned in Inspector!");
        }

        if (loadingText != null)
        {
            loadingText.text = isHost ? "Đang tạo phòng..." : "Đang vào phòng...";
        }
        else
        {
            Debug.LogWarning("[LoadingUIManager] loadingText is not assigned in Inspector!");
        }

        // Reset rotation
        if (loadingIcon != null)
        {
            loadingIcon.transform.rotation = Quaternion.identity;
        }

        // Lưu reference của NetworkRunner hiện tại để dùng khi thoát
        currentNetworkRunner = FindObjectOfType<NetworkRunner>();
    }

    /// <summary>
    /// Ẩn loading panel khi tìm thấy đối thủ
    /// </summary>
    public void HideLoading()
    {
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
            isLoading = false;
            
            Debug.Log("[LoadingUIManager] Loading panel hidden - Opponent found!");
        }
        else
        {
            Debug.LogWarning("[LoadingUIManager] loadingPanel is not assigned in Inspector!");
        }
    }

    /// <summary>
    /// Kiểm tra xem loading panel có đang hiển thị không
    /// </summary>
    public bool IsLoading() => isLoading;

    /// <summary>
    /// Xử lý khi nhấn nút back thoát khỏi loading
    /// </summary>
    public void OnBackLoading()
    {
        Debug.Log("[LoadingUIManager] Back button clicked - Exiting loading");
        
        // Ẩn loading panel
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
            isLoading = false;
        }

        // Dừng NetworkRunner nếu đang chạy
        if (currentNetworkRunner != null)
        {
            Debug.Log("[LoadingUIManager] Shutting down NetworkRunner");
            Destroy(currentNetworkRunner.gameObject);
        }

        // Quay lại Startup Scene
        Debug.Log("[LoadingUIManager] Loading Startup Scene");
        SceneManager.LoadScene(0);
    }
}
