using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerNameManager : MonoBehaviour
{
    [SerializeField] private GameObject profilePanel; // Panel showing player name
    [SerializeField] private TextMeshProUGUI playerNameText; // Text displaying player name
    [SerializeField] private Button profileButton; // Button to open SetNamePanel

    [SerializeField] private GameObject setNamePanel; // Panel for setting player name
    [SerializeField] private TMP_InputField setNameInputField; // Input field for new name
    [SerializeField] private Button setNameConfirmButton; // Button to confirm name change
    [SerializeField] private Button setNameBackButton; // Button to close SetNamePanel

    private string currentPlayerName = "user1"; // Default player name
    private const string PLAYER_NAME_KEY = "PlayerName"; // Key for PlayerPrefs

    private void Start()
    {
        // Load player name from PlayerPrefs, use default if not set
        currentPlayerName = PlayerPrefs.GetString(PLAYER_NAME_KEY, "user1");

        // Display current player name
        if (playerNameText != null)
        {
            playerNameText.text = currentPlayerName;
        }
        else
        {
            Debug.LogWarning("[PlayerNameManager] playerNameText is not assigned in Inspector!");
        }

        // Setup button listeners
        if (profileButton != null)
            profileButton.onClick.AddListener(OnProfileButtonClick);
        else
            Debug.LogWarning("[PlayerNameManager] profileButton is not assigned in Inspector!");

        if (setNameConfirmButton != null)
            setNameConfirmButton.onClick.AddListener(OnSetNameConfirmClick);
        else
            Debug.LogWarning("[PlayerNameManager] setNameConfirmButton is not assigned in Inspector!");

        if (setNameBackButton != null)
            setNameBackButton.onClick.AddListener(OnSetNameBackClick);
        else
            Debug.LogWarning("[PlayerNameManager] setNameBackButton is not assigned in Inspector!");

        // Initial state: SetNamePanel should be hidden
        if (setNamePanel != null)
        {
            setNamePanel.SetActive(false);
            Debug.Log("[PlayerNameManager] SetNamePanel initialized as inactive");
        }
        else
        {
            Debug.LogWarning("[PlayerNameManager] setNamePanel is not assigned in Inspector!");
        }
    }

    /// <summary>
    /// Called when ProfileButton is clicked - shows SetNamePanel
    /// </summary>
    private void OnProfileButtonClick()
    {
        Debug.Log("[PlayerNameManager] Profile button clicked - Opening SetNamePanel");
        
        if (setNamePanel == null)
        {
            Debug.LogWarning("[PlayerNameManager] setNamePanel is not assigned!");
            return;
        }

        setNamePanel.SetActive(true);

        // Pre-fill input field with current player name
        if (setNameInputField != null)
        {
            setNameInputField.text = currentPlayerName;
            setNameInputField.ActivateInputField();
            Debug.Log("[PlayerNameManager] SetNameInputField populated with current name: " + currentPlayerName);
        }
        else
        {
            Debug.LogWarning("[PlayerNameManager] setNameInputField is not assigned!");
        }
    }

    /// <summary>
    /// Called when ConfirmButton is clicked - saves new player name
    /// </summary>
    private void OnSetNameConfirmClick()
    {
        if (setNameInputField == null)
        {
            Debug.LogWarning("[PlayerNameManager] setNameInputField is not assigned!");
            return;
        }

        string newName = setNameInputField.text.Trim();

        // Validate name
        if (string.IsNullOrEmpty(newName))
        {
            Debug.LogWarning("[PlayerNameManager] Player name cannot be empty");
            return;
        }

        // Limit name length to reasonable value (e.g., 20 characters)
        if (newName.Length > 20)
        {
            newName = newName.Substring(0, 20);
            Debug.Log("[PlayerNameManager] Name truncated to 20 characters");
        }

        // Update current player name
        currentPlayerName = newName;

        // Save to PlayerPrefs
        PlayerPrefs.SetString(PLAYER_NAME_KEY, currentPlayerName);
        PlayerPrefs.Save();
        Debug.Log("[PlayerNameManager] Player name saved: " + currentPlayerName);

        // Update UI
        if (playerNameText != null)
        {
            playerNameText.text = currentPlayerName;
        }

        // Close SetNamePanel
        OnSetNameBackClick();
    }

    /// <summary>
    /// Called when BackButton is clicked - closes SetNamePanel without saving
    /// </summary>
    private void OnSetNameBackClick()
    {
        Debug.Log("[PlayerNameManager] Back button clicked - Closing SetNamePanel");
        
        if (setNamePanel != null)
        {
            setNamePanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[PlayerNameManager] setNamePanel is not assigned!");
        }
    }

    /// <summary>
    /// Get the current player name
    /// </summary>
    public string GetPlayerName()
    {
        return currentPlayerName;
    }

    /// <summary>
    /// Set player name programmatically
    /// </summary>
    public void SetPlayerName(string newName)
    {
        if (!string.IsNullOrEmpty(newName))
        {
            currentPlayerName = newName;
            PlayerPrefs.SetString(PLAYER_NAME_KEY, currentPlayerName);
            PlayerPrefs.Save();
            
            if (playerNameText != null)
            {
                playerNameText.text = currentPlayerName;
            }

            Debug.Log("[PlayerNameManager] Player name changed to: " + currentPlayerName);
        }
    }
}
