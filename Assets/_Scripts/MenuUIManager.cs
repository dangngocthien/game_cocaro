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

    private void Start()
    {
        if (hostButton != null)
            hostButton.onClick.AddListener(OnHostClick);

        if (clientButton != null)
            clientButton.onClick.AddListener(OnClientClick);
    }

    public void OnHostClick()
    {
        Debug.Log("[MenuUIManager] Starting as Host");
        networkLauncher.StartAsHost();
    }

    public void OnClientClick()
    {
        Debug.Log("[MenuUIManager] Starting as Client");
        networkLauncher.StartAsClient();
    }
}
