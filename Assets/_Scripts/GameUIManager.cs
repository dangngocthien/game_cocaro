using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


public class GameUIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI currentTurnText;
    [SerializeField] private TextMeshProUGUI playerSymbolText;
    [SerializeField] private TextMeshProUGUI moveCountText;
    [SerializeField] private TextMeshProUGUI connectionStatusText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private Button backToMenuButton;

    private void Start()
    {
        if (backToMenuButton != null)
            backToMenuButton.onClick.AddListener(OnBackToMenuClick);

        UpdateConnectionStatus("CONNECTED");
    }

    public void UpdateUI(bool isHost, char playerSymbol, bool isCurrentPlayerTurn)
    {
        if (currentTurnText != null)
            currentTurnText.text = isCurrentPlayerTurn ? "YOUR TURN" : "OPPONENT TURN";

        if (playerSymbolText != null)
            playerSymbolText.text = $"You are: {playerSymbol}";

        if (moveCountText != null)
            moveCountText.text = $"Moves: {NetworkGameManager.Instance.GetMoveCount()}";
    }

    public void UpdateConnectionStatus(string status)
    {
        if (connectionStatusText != null)
            connectionStatusText.text = $"Status: {status}";
    }

    public void ShowGameOverPanel(string result)
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (resultText != null)
            resultText.text = result;
    }

    public void OnBackToMenuClick()
    {
        SceneManager.LoadScene(0); // Load Startup Scene
    }
}