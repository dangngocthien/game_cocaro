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

        isGameReady = true;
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

        if (gameUIManager != null)
        {
            gameUIManager.UpdateUI(isServer, (char)myPlayerSymbol, isMyTurn);
            gameUIManager.UpdateConnectionStatus("CONNECTED");
        }
    }

    public override void Spawned()
    {
        Debug.Log("[NetworkGameManager] Spawned called - Network is ready!");
        OnNetworkSpawned();
    }

    private void Update()
    {
        if (!isGameReady || !isMyTurn)
            return;

        HandleMouseInput();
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
                string resultMsg = symbolChar == 'X' ? "HOST (X) WINS!" : "CLIENT (O) WINS!";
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

    public int GetMoveCount()
    {
        return moveCount;
    }
}