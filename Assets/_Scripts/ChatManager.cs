using Fusion;
using UnityEngine;
using System.Collections.Generic;

public class ChatManager : NetworkBehaviour
{
    public static ChatManager Instance { get; private set; }

    [SerializeField] private ChatUIManager chatUIManager;

    // L?u tr? tin nh?n (max 50 tin nh?n)
    private List<ChatMessage> messages = new List<ChatMessage>();
    private const int MAX_MESSAGES = 50;

    // Struct ?? l?u tin nh?n
    public struct ChatMessage
    {
        public string playerName;
        public string message;
        public float timestamp;

        public ChatMessage(string name, string msg)
        {
            playerName = name;
            message = msg;
            timestamp = Time.time;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetChatUIManager(ChatUIManager chatUI) => chatUIManager = chatUI;

    /// <summary>
    /// G?i tin nh?n chat ??n t?t c? player
    /// </summary>
    public void SendMessage(string messageText)
    {
        if (string.IsNullOrEmpty(messageText))
        {
            Debug.LogWarning("[ChatManager] Cannot send empty message");
            return;
        }

        // L?y tên player hi?n t?i
        NetworkRunner runner = NetworkedLauncher.CurrentRunner;
        if (runner == null)
        {
            Debug.LogError("[ChatManager] Runner not found!");
            return;
        }

        string playerName = runner.IsServer ? "HOST (X)" : "CLIENT (O)";

        // G?i RPC ??n t?t c? player
        RPC_BroadcastMessage(playerName, messageText);
    }

    /// <summary>
    /// RPC ?? broadcast tin nh?n ??n t?t c? player
    /// </summary>
    [Rpc(RpcSources.All, RpcTargets.All)]
    private void RPC_BroadcastMessage(string playerName, string messageText)
    {
        // T?o tin nh?n
        ChatMessage newMessage = new ChatMessage(playerName, messageText);

        // Thêm vào danh sách
        messages.Add(newMessage);
        if (messages.Count > MAX_MESSAGES)
        {
            messages.RemoveAt(0); // Xóa tin nh?n c? nh?t
        }

        // C?p nh?t UI
        if (chatUIManager != null)
        {
            chatUIManager.AddMessageToUI(playerName, messageText);
            Debug.Log($"[ChatManager] Message from {playerName}: {messageText}");
        }
        else
        {
            Debug.LogWarning("[ChatManager] ChatUIManager is null!");
        }
    }

    /// <summary>
    /// L?y t?t c? tin nh?n
    /// </summary>
    public List<ChatMessage> GetAllMessages() => new List<ChatMessage>(messages);

    /// <summary>
    /// Xóa t?t c? tin nh?n
    /// </summary>
    public void ClearMessages()
    {
        messages.Clear();
        if (chatUIManager != null)
        {
            chatUIManager.ClearAllMessages();
        }
    }

    /// <summary>
    /// L?y s? tin nh?n hi?n t?i
    /// </summary>
    public int GetMessageCount() => messages.Count;
}
