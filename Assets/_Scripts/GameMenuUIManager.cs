using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameMenuUIManager : MonoBehaviour
{
    // Game Menu Panel
    [SerializeField] private GameObject menuPanel; // Menu panel during game
    [SerializeField] private Button drawButton; // Draw button in menu
    [SerializeField] private Button giveUpButton; // Give up button in menu

    // Give Up confirmation
    [SerializeField] private GameObject giveUpPanel; // Confirmation panel
    [SerializeField] private Button noButton; // Don't give up
    [SerializeField] private Button yesButton; // Confirm give up

    // Leave Game confirmation
    [SerializeField] private GameObject leaveGamePanel; // Leave game confirmation panel
    [SerializeField] private Button leaveGameNoButton; // Don't leave
    [SerializeField] private Button leaveGameYesButton; // Confirm leave

    // Draw Request Panel (reuse GiveUpPanel)
    [SerializeField] private GameObject drawRequestPanel; // Panel to show draw request
    [SerializeField] private Button drawAcceptButton; // Accept draw button
    [SerializeField] private Button drawRejectButton; // Reject draw button

    private bool isLeaveGameConfirmation = false; // Track if confirmation is for leaving game
    private bool isFourSymbolWarningActive = false; // Track if the 4-symbol warning is active

    private void Start()
    {

        if (drawButton != null)
            drawButton.onClick.AddListener(OnDrawClick);

        if (giveUpButton != null)
            giveUpButton.onClick.AddListener(OnGiveUpClick);

        // Give up confirmation buttons
        if (noButton != null)
            noButton.onClick.AddListener(OnGiveUpNoClick);

        if (yesButton != null)
            yesButton.onClick.AddListener(OnGiveUpYesClick);

        // Leave game confirmation buttons
        if (leaveGameNoButton != null)
            leaveGameNoButton.onClick.AddListener(OnLeaveGameNoClick);

        if (leaveGameYesButton != null)
            leaveGameYesButton.onClick.AddListener(OnLeaveGameYesClick);

        // Draw request buttons
        if (drawAcceptButton != null)
            drawAcceptButton.onClick.AddListener(OnDrawAcceptClick);

        if (drawRejectButton != null)
            drawRejectButton.onClick.AddListener(OnDrawRejectClick);

        // Initial state
        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (giveUpPanel != null)
            giveUpPanel.SetActive(false);

        if (leaveGamePanel != null)
            leaveGamePanel.SetActive(false);

        if (drawRequestPanel != null)
            drawRequestPanel.SetActive(false);
    }

    // ========== GAME MENU ==========

    private void OnDrawClick()
    {
        Debug.Log("[GameMenuUIManager] Draw button clicked");
        menuPanel.SetActive(false);
        // Send draw request RPC to the network
        NetworkGameManager gameManager = NetworkGameManager.Instance;
        if (gameManager != null)
        {
            byte playerSymbol = gameManager.GetPlayerSymbol();
            gameManager.RPC_RequestDraw(playerSymbol);
        }
        else
        {
            Debug.LogError("[GameMenuUIManager] NetworkGameManager instance not found!");
        }
    }

    private void OnGiveUpClick()
    {
        Debug.Log("[GameMenuUIManager] Give up button clicked - Showing confirmation");
        menuPanel.SetActive(false);
        
        if (giveUpPanel != null)
        {
            giveUpPanel.SetActive(true);
        }
    }

    private void OnGiveUpNoClick()
    {
        Debug.Log("[GameMenuUIManager] Give up NO button clicked - Closing panel");
        
        if (giveUpPanel != null)
        {
            giveUpPanel.SetActive(false);
        }
    }

    private void OnGiveUpYesClick()
    {
        Debug.Log("[GameMenuUIManager] Give up YES button clicked - Player surrendered");
        
        if (giveUpPanel != null)
        {
            giveUpPanel.SetActive(false);
        }

        // Get the NetworkGameManager and send give up RPC with player's symbol
        NetworkGameManager gameManager = NetworkGameManager.Instance;
        if (gameManager != null)
        {
            // Get the player's symbol from NetworkGameManager
            byte playerSymbol = gameManager.GetPlayerSymbol();
            
            // Player is giving up - opponent wins
            Debug.Log("[GameMenuUIManager] Player confirmed giving up - opponent wins");
            gameManager.RPC_PlayerGiveUp(playerSymbol);
        }
        else
        {
            Debug.LogError("[GameMenuUIManager] NetworkGameManager instance not found!");
        }
    }

    private void OnDrawAcceptClick()
    {
        Debug.Log("[GameMenuUIManager] Draw accepted - Notifying opponent");
        drawRequestPanel.SetActive(false);

        // Notify opponent about the draw acceptance
        NetworkGameManager gameManager = NetworkGameManager.Instance;
        if (gameManager != null)
        {
            gameManager.RPC_AcceptDraw();
        }
        else
        {
            Debug.LogError("[GameMenuUIManager] NetworkGameManager instance not found!");
        }
    }

    private void OnDrawRejectClick()
    {
        Debug.Log("[GameMenuUIManager] Draw rejected - Notifying opponent");
        drawRequestPanel.SetActive(false);

        // Notify opponent about the draw rejection
        NetworkGameManager gameManager = NetworkGameManager.Instance;
        if (gameManager != null)
        {
            gameManager.RPC_RejectDraw();
        }
        else
        {
            Debug.LogError("[GameMenuUIManager] NetworkGameManager instance not found!");
        }
    }

    /// <summary>
    /// Called by GameUIManager when menu button is clicked
    /// </summary>
    public void ToggleGameMenu()
    {
        if (menuPanel == null)
        {
            Debug.LogWarning("[GameMenuUIManager] menuPanel is not assigned!");
            return;
        }

        bool isActive = menuPanel.activeSelf;
        menuPanel.SetActive(!isActive);
        
        Debug.Log($"[GameMenuUIManager] Game menu toggled: {!isActive}");
    }

    /// <summary>
    /// Show the draw request panel with the opponent's draw request
    /// /// </summary>
    /// <param name="opponentSymbol">The symbol of the opponent who requested the draw</param>
    public void ShowDrawRequestPanel(byte opponentSymbol)
    {
        if (drawRequestPanel == null)
        {
            Debug.LogError("[GameMenuUIManager] Draw request panel or text not assigned!");
            return;
        }


        // Show the draw request panel
        drawRequestPanel.SetActive(true);
    }

    /// <summary>
    /// Show the draw request panel with the opponent's draw request
    /// /// </summary>
    /// <param name="requestMessage">The draw request message</param>
    public void ShowDrawRequest(string requestMessage)
    {
        if (drawRequestPanel == null)
        {
            Debug.LogError("[GameMenuUIManager] Draw request panel or text not assigned!");
            return;
        }


        // Show the draw request panel
        drawRequestPanel.SetActive(true);
        Debug.Log("[GameMenuUIManager] Draw request panel shown: " + requestMessage);
    }

    /// <summary>
    /// Hide the draw request panel
    /// </summary>
    public void HideDrawRequest()
    {
        if (drawRequestPanel != null)
        {
            drawRequestPanel.SetActive(false);
            Debug.Log("[GameMenuUIManager] Draw request panel hidden");
        }
    }

    /// <summary>
    /// Show warning when a player reaches 4 in a row (multiple lines supported)
    /// </summary>
    public void Show4InARowWarning(string playerName, List<Vector3[]> all4InARowPositions)
    {
        Debug.Log($"[GameMenuUIManager] ⚠️ WARNING: {playerName} has {all4InARowPositions.Count} line(s) of 4 in a row!");
        
        // Find SymbolRenderer once and highlight all lines at once
        SymbolRenderer symbolRenderer = FindObjectOfType<SymbolRenderer>();
        if (symbolRenderer == null)
        {
            Debug.LogWarning("[GameMenuUIManager] SymbolRenderer not found!");
            return;
        }

        // Highlight each line (but all together, no restart)
        foreach (var symbolPositions in all4InARowPositions)
        {
            if (symbolPositions != null && symbolPositions.Length >= 4)
            {
                symbolRenderer.HighlightSymbols(symbolPositions);
                Debug.Log($"[GameMenuUIManager] Highlighted {symbolPositions.Length} symbols");
            }
        }
    }

    /// <summary>
    /// Overload: Single line (for backwards compatibility)
    /// </summary>
    public void Show4InARowWarning(string playerName, Vector3[] symbolPositions)
    {
        var list = new List<Vector3[]> { symbolPositions };
        Show4InARowWarning(playerName, list);
    }

    /// <summary>
    /// Show the leave game confirmation panel
    /// /// </summary>
    public void ShowLeaveGameConfirmation()
    {
        Debug.Log("[GameMenuUIManager] Leave game button clicked - Showing confirmation");
        menuPanel.SetActive(false);
        
        if (leaveGamePanel != null)
        {
            leaveGamePanel.SetActive(true);
        }
    }

    private void OnLeaveGameNoClick()
    {
        Debug.Log("[GameMenuUIManager] Leave game NO button clicked - Closing panel");
        
        if (leaveGamePanel != null)
        {
            leaveGamePanel.SetActive(false);
        }
    }

    private void OnLeaveGameYesClick()
    {
        Debug.Log("[GameMenuUIManager] Leave game YES button clicked - Player leaving");
        
        if (leaveGamePanel != null)
        {
            leaveGamePanel.SetActive(false);
        }

        // Get the NetworkGameManager and send leave game RPC
        NetworkGameManager gameManager = NetworkGameManager.Instance;
        if (gameManager != null)
        {
            // Get the player's symbol from NetworkGameManager
            byte playerSymbol = gameManager.GetPlayerSymbol();
            
            // Player is leaving the game - opponent wins
            Debug.Log("[GameMenuUIManager] Player confirmed leaving - opponent wins");
            byte winnerSymbol = (byte)(playerSymbol == 88 ? 79 : 88); // Opponent wins
            gameManager.RPC_PlayerLeaveGame(winnerSymbol);
        }
        else
        {
            Debug.LogError("[GameMenuUIManager] NetworkGameManager instance not found!");
        }
    }
}
