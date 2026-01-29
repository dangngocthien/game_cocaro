using Fusion;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Fusion.Sockets;

public class NetworkedLauncher : MonoBehaviour, INetworkRunnerCallbacks
{
    private NetworkRunner networkRunner;
    public static NetworkRunner CurrentRunner { get; private set; }

    // Đảm bảo Index này đúng với Build Settings
    private const int GameSceneIndex = 1;

    public void StartAsHost()
    {
        StartCoroutine(LaunchNetwork(GameMode.Host));
    }

    public void StartAsClient()
    {
        StartCoroutine(LaunchNetwork(GameMode.Client));
    }

    private IEnumerator LaunchNetwork(GameMode gameMode)
    {
        // 1. Dọn dẹp Runner cũ nếu có
        NetworkRunner existingRunner = FindObjectOfType<NetworkRunner>();
        if (existingRunner != null)
        {
            Destroy(existingRunner.gameObject);
        }

        // 2. Tạo Runner mới
        GameObject networkRunnerObject = new GameObject("NetworkRunner");
        networkRunner = networkRunnerObject.AddComponent<NetworkRunner>();
        DontDestroyOnLoad(networkRunnerObject);

        // Thêm các component bắt buộc
        var sceneManager = networkRunnerObject.GetComponent<INetworkSceneManager>();
        if (sceneManager == null)
        {
            // Fusion tự động dùng cái này để load scene
            sceneManager = networkRunnerObject.AddComponent<NetworkSceneManagerDefault>();
        }

        var objectProvider = networkRunnerObject.GetComponent<INetworkObjectProvider>();
        if (objectProvider == null)
        {
            objectProvider = networkRunnerObject.AddComponent<NetworkObjectProviderDefault>();
        }

        networkRunner.AddCallbacks(this);

        // 3. Cấu hình StartGameArgs
        var startGameArgs = new StartGameArgs
        {
            GameMode = gameMode,
            Address = NetAddress.Any(),
            SceneManager = sceneManager,
            ObjectProvider = objectProvider,
            // QUAN TRỌNG: Chỉ Host mới được quyền quy định Scene khi bắt đầu
            // Client sẽ tự động theo Host
            Scene = (gameMode == GameMode.Host) ? SceneRef.FromIndex(GameSceneIndex) : default
        };

        // 4. Bắt đầu Game
        Debug.Log($"[NetworkedLauncher] Starting as {gameMode}...");
        var startTask = networkRunner.StartGame(startGameArgs);

        while (!startTask.IsCompleted)
        {
            yield return null;
        }

        if (startTask.IsFaulted)
        {
            Debug.LogError($"[NetworkedLauncher] Failed to start network: {startTask.Exception}");
            yield break;
        }

        Debug.Log($"[NetworkedLauncher] {gameMode} started successfully");
        CurrentRunner = networkRunner;  // ← THÊM DÒNG NÀY

        // --- XOÁ BỎ ĐOẠN CODE NÀY ---
        // yield return SceneManager.LoadSceneAsync(GameSceneIndex, LoadSceneMode.Single);
        // -----------------------------

        // GIẢI THÍCH:
        // - Với HOST: Thuộc tính `Scene = ...` ở trên đã làm việc load scene rồi.
        // - Với CLIENT: NetworkSceneManager sẽ tự động nhận lệnh từ Host và load scene.
        // Bạn không cần làm gì cả.
    }

    // ... (Giữ nguyên các hàm Callback phía dưới) ...
    public void OnConnectedToServer(NetworkRunner runner) { Debug.Log("Connected to Server"); }
    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    public void OnSessionListUpdated(NetworkRunner runner, System.Collections.Generic.List<SessionInfo> sessionList) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, System.Collections.Generic.Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, System.ArraySegment<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }

    // Callback này sẽ báo khi Scene load xong
    public void OnSceneLoadDone(NetworkRunner runner)
    {
        Debug.Log("[NetworkedLauncher] OnSceneLoadDone - Scene synced and loaded!");
        
        // Tìm NetworkGameManager đã có sẵn trong scene
        var networkGameManager = FindObjectOfType<NetworkGameManager>();
        if (networkGameManager != null)
        {
            Debug.Log("[NetworkedLauncher] NetworkGameManager found, initializing...");
            networkGameManager.OnNetworkSpawned();
        }
        else
        {
            Debug.LogError("[NetworkedLauncher] NetworkGameManager not found in scene!");
        }
    }

    public void OnSceneLoadStart(NetworkRunner runner) { }
    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
    public void OnInput(NetworkRunner runner, NetworkInput input) { }
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player) { }
    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
}