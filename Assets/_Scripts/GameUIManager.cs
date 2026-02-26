using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    // Top Bar
    [SerializeField] private Button backButton; // Back arrow button
    [SerializeField] private TextMeshProUGUI statusText; // "Gomoku (Lượt tự do): 19x19"
    
    // Loading Panel (When creating/joining room)
    [SerializeField] private LoadingUIManager loadingUIManager;
    
    // Search Area (When searching for opponent)
    [SerializeField] private GameObject searchingPanel; // Shows when searching
    [SerializeField] private TextMeshProUGUI searchStatusText; // "Đang tìm kiếm đối thủ..."
    
    // Player Info (After game starts)
    [SerializeField] private GameObject playerInfoPanel; // Panel containing opponent and your symbol text
    [SerializeField] private TextMeshProUGUI opponentText; // "Đối thủ (X)" - appears after found opponent
    [SerializeField] private TextMeshProUGUI yourSymbolText; // "Bạn (O)" - always shows player symbol
    
    // Bottom Bar
    [SerializeField] private Button menuButton; // Menu button (left)
    [SerializeField] private Button chatButton; // Chat button (middle)
    
    // Menu Panel (in-game menu)
    [SerializeField] private GameObject menuPanel; // Panel containing exit, draw, giveup options
    
    // Game Over Panel
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private Button backToMenuButton;

    private bool isGameStarted = false;
    private bool isSearching = true;
    private char myPlayerSymbol;
    private bool isHost = false;

    private void Start()
    {
        if (backButton != null)
            backButton.onClick.AddListener(OnBackClick);
        
        if (menuButton != null)
            menuButton.onClick.AddListener(OnMenuClick);
        
        if (chatButton != null)
            chatButton.onClick.AddListener(OnChatClick);
        
        if (backToMenuButton != null)
            backToMenuButton.onClick.AddListener(OnBackToMenuClick);

        // Initial state: Show searching panel
        ShowSearchingState();
    }

    /// <summary>
    /// When player first enters - show searching for opponent state
    /// </summary>
    public void ShowSearchingState()
    {
        isSearching = true;
        isGameStarted = false;
        
        Debug.Log("[GameUIManager] ShowSearchingState called");
        
        // Show searching panel
        if (searchingPanel != null)
        {
            searchingPanel.SetActive(true);
            Debug.Log("[GameUIManager] SearchingPanel activated");
        }
        else
        {
            Debug.LogWarning("[GameUIManager] searchingPanel is not assigned in Inspector!");
        }
        
        if (searchStatusText != null)
        {
            searchStatusText.text = "Đang tìm kiếm đối thủ...";
            Debug.Log("[GameUIManager] SearchStatusText updated to 'Đang tìm kiếm đối thủ...'" );
        }
        else
        {
            Debug.LogWarning("[GameUIManager] searchStatusText is not assigned in Inspector!");
        }
        
        // Hide player info panel
        if (playerInfoPanel != null)
        {
            playerInfoPanel.SetActive(false);
            Debug.Log("[GameUIManager] PlayerInfoPanel deactivated");
        }
        else
        {
            Debug.LogWarning("[GameUIManager] playerInfoPanel is not assigned in Inspector!");
        }
        
        // Hide game over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        if (statusText != null)
            statusText.text = "Gomoku (Lượt tự do): 19x19";
    }

    /// <summary>
    /// When opponent found - game starts
    /// </summary>
    public void OnOpponentFound()
    {
        isSearching = false;
        isGameStarted = true;
        
        Debug.Log("[GameUIManager] OnOpponentFound called - Opponent has joined!");
        
        // Hide loading panel
        if (loadingUIManager != null)
        {
            loadingUIManager.HideLoading();
            Debug.Log("[GameUIManager] Loading panel hidden");
        }
        
        // Hide searching panel
        if (searchingPanel != null)
        {
            searchingPanel.SetActive(false);
            Debug.Log("[GameUIManager] SearchingPanel deactivated");
        }
        else
        {
            Debug.LogWarning("[GameUIManager] searchingPanel is not assigned in Inspector!");
        }
        
        // Show player info panel
        if (playerInfoPanel != null)
        {
            playerInfoPanel.SetActive(true);
            Debug.Log("[GameUIManager] PlayerInfoPanel activated - Game can start!");
        }
        else
        {
            Debug.LogWarning("[GameUIManager] playerInfoPanel is not assigned in Inspector!");
        }
    }

    /// <summary>
    /// Update UI with player info after game starts
    /// </summary>
    public void UpdateUI(bool isHostParam, char playerSymbol, bool isCurrentPlayerTurn)
    {
        // Ensure opponent panel is shown
        if (!isGameStarted)
        {
            OnOpponentFound();
        }

        isHost = isHostParam;
        myPlayerSymbol = playerSymbol;

        // Update your symbol display
        if (yourSymbolText != null)
        {
            string symbolColor = playerSymbol == 'X' ? "<color=red>X</color>" : "<color=blue>O</color>";
            yourSymbolText.text = $"Bạn ({symbolColor})";
        }
        else
        {
            Debug.LogWarning("[GameUIManager] yourSymbolText is not assigned in Inspector!");
        }

        // Update opponent display - only show if game started
        if (opponentText != null && isGameStarted)
        {
            string oppColor = playerSymbol == 'X' ? "<color=blue>O</color>" : "<color=red>X</color>";
            opponentText.text = $"Đối thủ ({oppColor})";
        }
        else if (opponentText == null)
        {
            Debug.LogWarning("[GameUIManager] opponentText is not assigned in Inspector!");
        }
    }

    public void ShowGameOverPanel(string result)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Debug.Log("[GameUIManager] GameOverPanel activated with result: " + result);
        }
        else
        {
            Debug.LogWarning("[GameUIManager] gameOverPanel is not assigned in Inspector!");
        }

        if (resultText != null)
        {
            resultText.text = result;
        }
        else
        {
            Debug.LogWarning("[GameUIManager] resultText is not assigned in Inspector!");
        }
    }

    // Public method to check if searching
    public bool IsSearching() => isSearching;

    // Public method to check if game started
    public bool IsGameStarted() => isGameStarted;

    private void OnBackClick()
    {
        Debug.Log("[GameUIManager] Back button clicked");
        
        // Check if game is started
        if (isGameStarted)
        {
            // Game is in progress - show confirmation panel before leaving
            Debug.Log("[GameUIManager] Game in progress - Showing leave confirmation panel");
            
            GameMenuUIManager gameMenuUIManager = FindObjectOfType<GameMenuUIManager>();
            if (gameMenuUIManager != null)
            {
                gameMenuUIManager.ShowLeaveGameConfirmation();
            }
        }
        else
        {
            // Still searching for opponent - can exit normally
            Debug.Log("[GameUIManager] Still searching - exiting normally");
            SceneManager.LoadScene(0); // Load Startup Scene
        }
    }

    private void OnMenuClick()
    {
        Debug.Log("[GameUIManager] Menu button clicked");
        
        // Tìm GameMenuUIManager và toggle menu
        GameMenuUIManager gameMenuUIManager = FindObjectOfType<GameMenuUIManager>();
        if (gameMenuUIManager != null)
        {
            gameMenuUIManager.ToggleGameMenu();
        }
        else
        {
            Debug.LogWarning("[GameUIManager] GameMenuUIManager not found in scene!");
        }
    }

    private void OnChatClick()
    {
        Debug.Log("[GameUIManager] Chat button clicked");
        
        // Tìm ChatUIManager và mở chat
        ChatUIManager chatUIManager = FindObjectOfType<ChatUIManager>();
        if (chatUIManager != null)
        {
            chatUIManager.ToggleChat();
        }
        else
        {
            Debug.LogWarning("[GameUIManager] ChatUIManager not found in scene!");
        }
    }

    public void OnBackToMenuClick()
    {
        SceneManager.LoadScene(0); // Load Startup Scene
    }
}