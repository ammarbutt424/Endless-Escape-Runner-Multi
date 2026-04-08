using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.SceneManagement;

public class NetworkGameManager : NetworkBehaviour
{
    public static NetworkGameManager Instance;
    public NetworkVariable<bool> isGameStarted = new NetworkVariable<bool>();
    public bool isFirstCalled = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnected;
        isGameStarted.OnValueChanged += OnGameStartedChanged;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= HandleClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= HandleClientDisconnected;
            isGameStarted.OnValueChanged -= OnGameStartedChanged;
        }
    }

    public void HandleClientConnected(ulong clientId)
    {
        if (NetworkManager.Singleton.ConnectedClients.Count == 2)
        {
            isGameStarted.Value = true;
        }
    }

    public void HandleClientDisconnected(ulong clientId)
    {
        if (NetworkManager.Singleton.ConnectedClients.Count < 2)
        {
            isGameStarted.Value = false;
        }

        if (NetworkManager.Singleton.ConnectedClients.Count == 1)
        {
            NotifyRemainingPlayers(clientId);
        }

        if (NetworkManager.Singleton.ConnectedClients.Count == 0)
        {
            SceneManager.LoadScene("MainMenu");
        }


    }

    public void OnGameStartedChanged(bool oldValue, bool newValue)
    {
        if (newValue)
        {
            Debug.Log("[NetworkGameManager] Game start state changed to true.");
            StartGame();
            StartGameClientRpc();
        }
    }

    [ClientRpc]
    public void StartGameClientRpc()
    {
        StartGame();
    }

    public void StartGame()
    {
        GameManager.instance.PushState("Game");
    }

    public void NotifyRemainingPlayers(ulong clientIdWhoDied)
    {
        foreach (var client in NetworkManager.Singleton.ConnectedClients)
        {
            if (client.Key == clientIdWhoDied)
            {
                SendLoseMessageClientRpc(client.Key);
                continue;
            }
            SendWinMessageClientRpc(client.Key);
        }
    }

    [ClientRpc]
    public void SendWinMessageClientRpc(ulong clientId)
    {
        if (NetworkManager.Singleton.LocalClientId == clientId)
        {
            Debug.Log("You win!");
            GameOverState.message = "You win!";
        }
    }

    [ClientRpc]
    public void SendLoseMessageClientRpc(ulong clientId)
    {
        if (NetworkManager.Singleton.LocalClientId == clientId)
        {
            Debug.Log("You Lose!");
            GameOverState.message = "You Lose!";
        }
    }
    [ServerRpc(RequireOwnership = false)]
    public void ClientDiedServerRpc(ulong clientIdWhoDied)
    {
        if (!isFirstCalled)
        {
            Debug.Log($"Client {clientIdWhoDied} died.");
            HandleGameOver(clientIdWhoDied);
            isFirstCalled = true;
        }
    }

    public void HandleGameOver(ulong clientIdWhoDied)
    {
        NotifyRemainingPlayers(clientIdWhoDied);
    }
}
