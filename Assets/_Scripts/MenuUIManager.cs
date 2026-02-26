using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fusion;

public class MenuUIManager : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private NetworkedLauncher networkLauncher;
    [SerializeField] private LoadingUIManager loadingUIManager;
    [SerializeField] private Button backLoadingButton; // Nút back trong loading panel

    private void Start()
    {
        if (hostButton != null)
            hostButton.onClick.AddListener(OnHostClick);

        if (clientButton != null)
            clientButton.onClick.AddListener(OnClientClick);

        // Gắn listener cho back button (nếu tồn tại)
        if (backLoadingButton != null)
        {
            backLoadingButton.onClick.AddListener(OnBackLoadingClick);
        }
    }

    public void OnHostClick()
    {
        Debug.Log("[MenuUIManager] Starting as Host");
        
        // Hiển thị loading panel
        if (loadingUIManager != null)
        {
            loadingUIManager.ShowLoading(isHost: true);
        }
        else
        {
            Debug.LogWarning("[MenuUIManager] loadingUIManager is not assigned!");
        }
        
        networkLauncher.StartAsHost();
    }

    public void OnClientClick()
    {
        Debug.Log("[MenuUIManager] Starting as Client");
        
        // Hiển thị loading panel
        if (loadingUIManager != null)
        {
            loadingUIManager.ShowLoading(isHost: false);
        }
        else
        {
            Debug.LogWarning("[MenuUIManager] loadingUIManager is not assigned!");
        }
        
        networkLauncher.StartAsClient();
    }

    /// <summary>
    /// Xử lý nút back trong loading panel
    /// </summary>
    private void OnBackLoadingClick()
    {
        Debug.Log("[MenuUIManager] Back loading button clicked");
        
        if (loadingUIManager != null)
        {
            loadingUIManager.OnBackLoading();
        }
    }
}
