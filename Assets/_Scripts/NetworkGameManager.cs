using Fusion;
using UnityEngine;

public class NetworkGameManager : NetworkBehaviour
{
    public static NetworkGameManager Instance { get; private set; }

    [SerializeField] private BoardManager boardManager;
    [SerializeField] private GameUIManager gameUIManager;

    // Logic lượt đi cục bộ
    private bool isMyTurn = false;
    private byte myPlayerSymbol;
    private bool isGameReady = false;
    private int moveCount = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetBoardManager(BoardManager bm) => boardManager = bm;
    public void SetGameUIManager(GameUIManager gum) => gameUIManager = gum;

    public void OnNetworkSpawned()
    {
        Debug.Log("[NetworkGameManager] OnNetworkSpawned called!");

        moveCount = 0;

        // Dùng static reference
        NetworkRunner runner = NetworkedLauncher.CurrentRunner;
        
        if (runner == null)
        {
            Debug.LogError("[NetworkGameManager] Runner not found!");
            return;
        }

        bool isServer = runner.IsServer;

        if (isServer)
        {
            myPlayerSymbol = 88; // 'X'
            isMyTurn = true;
            Debug.Log("I am HOST (X) - My Turn");
        }
        else
        {
            myPlayerSymbol = 79; // 'O'
            isMyTurn = false;
            Debug.Log("I am CLIENT (O) - Opponent Turn");
        }

        // ⭐ CHỈ kích hoạt game khi có đủ 2 player trong room
        // Kiểm tra số player kết nối với runner
        if (runner.SessionInfo.PlayerCount >= 2)
        {
            Debug.Log($"[NetworkGameManager] Game Ready! {runner.SessionInfo.PlayerCount} players connected");
            isGameReady = true;
            
            if (gameUIManager != null)
            {
                gameUIManager.OnOpponentFound();
                gameUIManager.UpdateUI(isServer, (char)myPlayerSymbol, isMyTurn);
                Debug.Log("[NetworkGameManager] UI updated - opponent found!");
            }
            else
            {
                Debug.LogError("[NetworkGameManager] GameUIManager is null!");
            }
            
            // Sync player names between Host and Client
            SyncPlayerNames(isServer);
        }
        else
        {
            Debug.Log($"[NetworkGameManager] Waiting for second player... ({runner.SessionInfo.PlayerCount}/2 players)");
            isGameReady = false;
        }
    }

    public override void Spawned()
    {
        Debug.Log("[NetworkGameManager] Spawned called - Network is ready!");
        OnNetworkSpawned();
    }

    private void Update()
    {
        // Double check: nếu chưa có đủ 2 player, không cho phép chơi
        NetworkRunner runner = NetworkedLauncher.CurrentRunner;
        if (runner != null && runner.SessionInfo.PlayerCount < 2)
        {
            isGameReady = false;
            return;
        }

        // Chỉ cho phép input khi:
        // 1. Game đã ready (opponent found)
        // 2. Đến lượt của player này
        if (!isGameReady || !isMyTurn)
            return;

        HandleMouseInput();
        HandleCameraInput();
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = 10f;
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

            // Lấy cell position từ BoardManager
            Vector3Int cellPos = boardManager.GetCellPosition(worldPos);
            
            if (boardManager.IsCellEmpty(cellPos))
            {
                Debug.Log($"[Click] Requesting move at cell {cellPos}");
                // Gửi cell position thay vì world position
                RPC_RequestMove(cellPos.x, cellPos.y, myPlayerSymbol);
                isMyTurn = false; // Tạm block input ngay
            }
        }
    }

    private void HandleCameraInput()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            CameraZoomController cameraController = Camera.main.GetComponent<CameraZoomController>();
            if (cameraController != null)
            {
                cameraController.ResetCamera();
            }
        }
    }

    // --- RPCs: Gửi cell X, Y thay vì Vector3 ---

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_RequestMove(int cellX, int cellY, byte symbol)
    {
        Vector3Int cellPos = new Vector3Int(cellX, cellY, 0);
        
        if (boardManager.IsCellEmpty(cellPos))
        {
            RPC_BroadcastMove(cellX, cellY, symbol);
        }
        else
        {
            // Nếu ô đã bị chiếm, cho phép player đánh lại
            RPC_RejectMove(symbol);
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_BroadcastMove(int cellX, int cellY, byte symbol)
    {
        Vector3Int cellPos = new Vector3Int(cellX, cellY, 0);
        char symbolChar = (char)symbol;
        
        Debug.Log($"[Broadcast] Drawing {symbolChar} at cell {cellPos}");

        if (boardManager.PlaceSymbolAtCell(cellPos, symbolChar))
        {
            moveCount++;

            if (boardManager.CheckWin(symbolChar))
            {
                string playerName = GetPlayerNameBySymbol(symbolChar);
                string resultMsg = $"{playerName} WINS!";
                if (gameUIManager != null)
                    gameUIManager.ShowGameOverPanel(resultMsg);
                isGameReady = false;
                return;
            }

            if (boardManager.CheckDraw())
            {
                if (gameUIManager != null)
                    gameUIManager.ShowGameOverPanel("DRAW!");
                isGameReady = false;
                return;
            }

            // Đổi lượt
            isMyTurn = (symbol != myPlayerSymbol);

            // Update UI - Dùng static reference thay vì Runner
            if (gameUIManager != null)
            {
                var runner = NetworkedLauncher.CurrentRunner;
                gameUIManager.UpdateUI(runner.IsServer, (char)myPlayerSymbol, isMyTurn);
            }

            // Check ALL 4 in a row positions and highlight them
            if (boardManager.CheckAll4InARow(symbolChar, out System.Collections.Generic.List<Vector3[]> all4InARowPositions))
            {
                string playerName = GetPlayerNameBySymbol(symbolChar);
                GameMenuUIManager gameMenuUIManager = FindObjectOfType<GameMenuUIManager>();
                if (gameMenuUIManager != null)
                {
                    // Highlight tất cả hàng 4 quân CÙNG LÚC (không loop)
                    gameMenuUIManager.Show4InARowWarning(playerName, all4InARowPositions);
                }
            }
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_RejectMove(byte symbol)
    {
        // Cho phép player này đánh lại
        if (symbol == myPlayerSymbol)
        {
            isMyTurn = true;
            Debug.Log("[RPC_RejectMove] Move rejected - try again");
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_PlayerGiveUp(byte surrenderedSymbol)
    {
        // Only host can process this
        NetworkRunner runner = NetworkedLauncher.CurrentRunner;
        if (runner == null || !runner.IsServer)
        {
            Debug.LogWarning("[RPC_PlayerGiveUp] Only host should process this!");
            return;
        }

        char surrenderedChar = (char)surrenderedSymbol;
        Debug.Log($"[RPC_PlayerGiveUp] Player {surrenderedChar} has surrendered!");
        
        // Determine the winner
        // If player with symbol X gave up, O wins, and vice versa
        byte winnerSymbol = (byte)(surrenderedSymbol == 88 ? 79 : 88); // 'X' = 88, 'O' = 79
        
        RPC_BroadcastGameOver(winnerSymbol);
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_BroadcastGameOver(byte winnerSymbol)
    {
        char winnerChar = (char)winnerSymbol;
        Debug.Log($"[RPC_BroadcastGameOver] Winner: {winnerChar}");
        
        string resultMsg;
        if (winnerChar == 'X' || winnerChar == 'O')
        {
            string playerName = GetPlayerNameBySymbol(winnerChar);
            resultMsg = $"{playerName} WINS!";
        }
        else
        {
            resultMsg = "DRAW!";
        }

        if (gameUIManager != null)
        {
            gameUIManager.ShowGameOverPanel(resultMsg);
        }
        
        isGameReady = false;
    }

    /// <summary>
    /// Get player name by their symbol (X or O)
    /// Uses PlayerPrefs first, then falls back to PlayerNameManager
    /// </summary>
    private string GetPlayerNameBySymbol(char symbol)
    {
        // Determine if this symbol is my symbol
        bool isMySymbol = (symbol == (char)myPlayerSymbol);
        
        // If it's my symbol, get my name
        if (isMySymbol)
        {
            string myName = PlayerPrefs.GetString("PlayerName", null);
            if (!string.IsNullOrEmpty(myName))
            {
                Debug.Log($"[NetworkGameManager] Got my name from PlayerPrefs: {myName}");
                return myName;
            }
            
            // Fallback: Try PlayerNameManager for my name
            PlayerNameManager playerNameManager = FindObjectOfType<PlayerNameManager>();
            if (playerNameManager != null)
            {
                string name = playerNameManager.GetPlayerName();
                if (!string.IsNullOrEmpty(name))
                {
                    Debug.Log($"[NetworkGameManager] Got my name from PlayerNameManager: {name}");
                    return name;
                }
            }
        }
        else
        {
            // If it's opponent's symbol, get opponent name
            string opponentName = PlayerPrefs.GetString("OpponentName", null);
            if (!string.IsNullOrEmpty(opponentName))
            {
                Debug.Log($"[NetworkGameManager] Got opponent name from PlayerPrefs: {opponentName}");
                return opponentName;
            }
        }
        
        // Last resort: Default name
        Debug.LogWarning($"[NetworkGameManager] Could not find player name for symbol {symbol}, using 'Player'");
        return "Player";
    }
    
    // ========== DRAW REQUEST SYSTEM ==========

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_RequestDraw(byte requestingPlayerSymbol)
    {
        // Only host can process this
        NetworkRunner runner = NetworkedLauncher.CurrentRunner;
        if (runner == null || !runner.IsServer)
        {
            Debug.LogWarning("[RPC_RequestDraw] Only host should process this!");
            return;
        }

        byte targetPlayerSymbol = (byte)(requestingPlayerSymbol == 88 ? 79 : 88); // If X requests, send to O, and vice versa
        Debug.Log($"[RPC_RequestDraw] Player {(char)requestingPlayerSymbol} requested draw. Sending to player {(char)targetPlayerSymbol}");
        
        RPC_BroadcastDrawRequest(targetPlayerSymbol);
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_BroadcastDrawRequest(byte targetPlayerSymbol)
    {
        Debug.Log($"[RPC_BroadcastDrawRequest] Broadcasting draw request to player {(char)targetPlayerSymbol}");
        
        // Only show draw request panel if this is the target player
        if (targetPlayerSymbol != myPlayerSymbol)
        {
            Debug.Log("[RPC_BroadcastDrawRequest] This draw request is not for me");
            return;
        }

        // Find GameMenuUIManager and show draw request
        GameMenuUIManager gameMenuUIManager = FindObjectOfType<GameMenuUIManager>();
        if (gameMenuUIManager != null)
        {
            gameMenuUIManager.ShowDrawRequest("Đối phương có muốn hòa, bạn có đồng ý không?");
        }
        else
        {
            Debug.LogWarning("[RPC_BroadcastDrawRequest] GameMenuUIManager not found!");
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_AcceptDraw()
    {
        // Only host can process this
        NetworkRunner runner = NetworkedLauncher.CurrentRunner;
        if (runner == null || !runner.IsServer)
        {
            Debug.LogWarning("[RPC_AcceptDraw] Only host should process this!");
            return;
        }

        Debug.Log("[RPC_AcceptDraw] Draw has been accepted by opponent!");
        
        RPC_BroadcastGameOver(0); // 0 = no winner (draw), we'll handle this specially
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_RejectDraw()
    {
        // Only host can process this
        NetworkRunner runner = NetworkedLauncher.CurrentRunner;
        if (runner == null || !runner.IsServer)
        {
            Debug.LogWarning("[RPC_RejectDraw] Only host should process this!");
            return;
        }

        Debug.Log("[RPC_RejectDraw] Draw has been rejected by opponent!");
        
        RPC_BroadcastDrawRejected();
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_BroadcastDrawRejected()
    {
        Debug.Log("[RPC_BroadcastDrawRejected] Draw request rejected - game continues");
        
        // Find GameMenuUIManager and hide draw request panel
        GameMenuUIManager gameMenuUIManager = FindObjectOfType<GameMenuUIManager>();
        if (gameMenuUIManager != null)
        {
            gameMenuUIManager.HideDrawRequest();
        }
        else
        {
            Debug.LogWarning("[RPC_BroadcastDrawRejected] GameMenuUIManager not found!");
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_PlayerLeaveGame(byte winnerSymbol)
    {
        // Only host can process this
        NetworkRunner runner = NetworkedLauncher.CurrentRunner;
        if (runner == null || !runner.IsServer)
        {
            Debug.LogWarning("[RPC_PlayerLeaveGame] Only host should process this!");
            return;
        }

        Debug.Log($"[RPC_PlayerLeaveGame] A player left the game - Winner is: {(char)winnerSymbol}");
        
        RPC_BroadcastGameOver(winnerSymbol);
    }

    public int GetMoveCount()
    {
        return moveCount;
    }

    // Hàm công khai để kiểm tra trạng thái game
    public bool IsGameReady() => isGameReady;

    // Hàm công khai để lấy symbol của player
    public byte GetPlayerSymbol() => myPlayerSymbol;

    /// <summary>
    /// Sync player names between Host and Client
    /// </summary>
    private void SyncPlayerNames(bool isHost)
    {
        string myName = PlayerPrefs.GetString("PlayerName", "user1");
        
        // Both Host and Client send their own name to everyone
        RPC_ReceiveOpponentName(myName);
        Debug.Log($"[NetworkGameManager] Sending my name: {myName}");
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    private void RPC_ReceiveOpponentName(string playerName)
    {
        // Check if this is NOT my own name
        string myName = PlayerPrefs.GetString("PlayerName", "user1");
        
        if (!string.IsNullOrEmpty(playerName) && playerName != myName)
        {
            // This is opponent's name, save it
            PlayerPrefs.SetString("OpponentName", playerName);
            PlayerPrefs.Save();
            Debug.Log($"[NetworkGameManager] Saved opponent name: {playerName}");
        }
    }
}