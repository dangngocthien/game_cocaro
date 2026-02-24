using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ChatUIManager : MonoBehaviour
{
    [SerializeField] private GameObject chatPanel; // Panel ch?a toàn b? chat
    [SerializeField] private TextMeshProUGUI chatDisplayText; // Text hi?n th? tin nh?n
    [SerializeField] private TMP_InputField chatInputField; // Input ?? nh?p tin nh?n
    [SerializeField] private Button sendButton; // Button g?i tin nh?n
    [SerializeField] private Button closeChatButton; // Button ?óng chat
    
    private ChatManager chatManager;
    private bool isChatOpen = false;

    private void Start()
    {
        // Tìm ChatManager
        chatManager = FindObjectOfType<ChatManager>();
        if (chatManager != null)
        {
            chatManager.SetChatUIManager(this);
            Debug.Log("[ChatUIManager] ChatManager found and connected");
        }
        else
        {
            Debug.LogWarning("[ChatUIManager] ChatManager not found in scene!");
        }

        // Setup button listeners
        if (sendButton != null)
            sendButton.onClick.AddListener(OnSendMessageClick);

        if (closeChatButton != null)
            closeChatButton.onClick.AddListener(OnCloseChatClick);

        if (chatInputField != null)
        {
            // Allow send on Enter key
            chatInputField.onSubmit.AddListener(OnInputSubmit);
        }

        // Initial state: chat panel hidden
        if (chatPanel != null)
        {
            chatPanel.SetActive(false);
            isChatOpen = false;
        }

        // Clear chat display initially
        if (chatDisplayText != null)
        {
            chatDisplayText.text = "";
        }

        Debug.Log("[ChatUIManager] ChatUIManager initialized");
    }

    /// <summary>
    /// M? panel chat
    /// </summary>
    public void OpenChat()
    {
        if (chatPanel != null)
        {
            chatPanel.SetActive(true);
            isChatOpen = true;
            Debug.Log("[ChatUIManager] Chat panel opened");

            // Focus input field
            if (chatInputField != null)
            {
                chatInputField.ActivateInputField();
                chatInputField.text = "";
            }
        }
        else
        {
            Debug.LogWarning("[ChatUIManager] chatPanel is not assigned!");
        }
    }

    /// <summary>
    /// ?óng panel chat
    /// </summary>
    public void CloseChat()
    {
        if (chatPanel != null)
        {
            chatPanel.SetActive(false);
            isChatOpen = false;
            Debug.Log("[ChatUIManager] Chat panel closed");

            // Deselect input field
            if (chatInputField != null)
            {
                chatInputField.DeactivateInputField();
            }
        }
    }

    /// <summary>
    /// Toggle chat panel (m?/?óng)
    /// </summary>
    public void ToggleChat()
    {
        if (isChatOpen)
        {
            CloseChat();
        }
        else
        {
            OpenChat();
        }
    }

    /// <summary>
    /// G?i tin nh?n khi click button
    /// </summary>
    private void OnSendMessageClick()
    {
        SendMessage();
    }

    /// <summary>
    /// G?i tin nh?n khi nh?n Enter
    /// </summary>
    private void OnInputSubmit(string text)
    {
        SendMessage();
    }

    /// <summary>
    /// G?i tin nh?n
    /// </summary>
    private void SendMessage()
    {
        if (chatInputField == null)
            return;

        string messageText = chatInputField.text.Trim();

        if (string.IsNullOrEmpty(messageText))
        {
            Debug.LogWarning("[ChatUIManager] Cannot send empty message");
            return;
        }

        if (chatManager == null)
        {
            Debug.LogError("[ChatUIManager] ChatManager is null!");
            return;
        }

        // G?i tin nh?n qua ChatManager
        chatManager.SendMessage(messageText);

        // Clear input field
        chatInputField.text = "";
        chatInputField.ActivateInputField(); // Keep focus for next message

        Debug.Log($"[ChatUIManager] Message sent: {messageText}");
    }

    /// <summary>
    /// Thêm tin nh?n vào UI
    /// </summary>
    public void AddMessageToUI(string playerName, string messageText)
    {
        if (chatDisplayText == null)
        {
            Debug.LogWarning("[ChatUIManager] chatDisplayText is not assigned!");
            return;
        }

        string formattedMessage = $"<b>{playerName}:</b> {messageText}";

        // Thêm vào text
        if (chatDisplayText.text.Length > 0)
        {
            chatDisplayText.text += "\n" + formattedMessage;
        }
        else
        {
            chatDisplayText.text = formattedMessage;
        }

        Canvas.ForceUpdateCanvases();
        if (chatDisplayText.GetComponent<ScrollRect>() != null)
        {
            chatDisplayText.GetComponent<ScrollRect>().verticalNormalizedPosition = 0f;
        }

        Debug.Log($"[ChatUIManager] Added message: {playerName}: {messageText}");
    }

    /// <summary>
    /// </summary>
    public void ClearAllMessages()
    {
        if (chatDisplayText != null)
        {
            chatDisplayText.text = "";
            Debug.Log("[ChatUIManager] All messages cleared");
        }
    }

    /// <summary>
    /// </summary>
    private void OnCloseChatClick()
    {
        CloseChat();
    }

    /// <summary>
    /// Check n?u chat ?ang m?
    /// </summary>
    public bool IsChatOpen() => isChatOpen;

    private void Update()
    {
        
    }
}
