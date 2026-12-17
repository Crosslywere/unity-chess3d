using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class NetworkConnection : MonoBehaviour
{
    [SerializeField] private string serverIP = "127.0.0.1";
    [SerializeField] private ushort port = 7777;

    private NetworkManager networkManager;

    private void Awake()
    {
        networkManager = NetworkManager.Singleton;

        if (networkManager == null)
        {
            Debug.LogError("NetworkManager not found!");
            return;
        }

        networkManager.OnClientConnectedCallback += OnClientConnected;
        networkManager.OnClientDisconnectCallback += OnClientDisconnected;
    }

    public void StartHost()
    {
        var transport =
            networkManager.GetComponent<UnityTransport>();

        transport.SetConnectionData(
            "0.0.0.0",
            port,
            "0.0.0.0"
        );

        bool started = networkManager.StartHost();

        Debug.Log(started
            ? "Host started successfully."
            : "Failed to start host.");
    }

    public void StartClient()
    {
        var transport =
            networkManager.GetComponent<UnityTransport>();

        transport.SetConnectionData(serverIP, port);

        bool started = networkManager.StartClient();

        Debug.Log(started
            ? "Client connection started."
            : "Failed to start client.");
    }

    private void OnClientConnected(ulong clientId)
    {
        Debug.Log($"Client connected: {clientId}");
    }

    private void OnClientDisconnected(ulong clientId)
    {
        Debug.Log($"Client disconnected: {clientId}");
    }

    private void OnDestroy()
    {
        if (networkManager == null)
            return;

        networkManager.OnClientConnectedCallback -= OnClientConnected;
        networkManager.OnClientDisconnectCallback -= OnClientDisconnected;
    }
}