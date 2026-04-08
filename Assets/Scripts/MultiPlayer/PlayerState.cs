using Unity.Netcode;
using UnityEngine;

public class PlayerState : NetworkBehaviour
{
    public NetworkVariable<int> Score = new NetworkVariable<int>();

    // Method to add score; should be called by server only
    public void AddScore(int scoreToAdd)
    {
        if (IsServer)
        {
            Score.Value += scoreToAdd;
            Debug.Log($"Score updated to {Score.Value}");
        }
        else
        {
            RequestScoreUpdateServerRpc(scoreToAdd);
        }
    }

    // Server RPC to request score update from clients
    [ServerRpc]
    public void RequestScoreUpdateServerRpc(int scoreToAdd)
    {
        AddScore(scoreToAdd);  // Validate and add score on server side
    }

    private void OnEnable()
    {
        Score.OnValueChanged += OnScoreChanged;
    }

    private void OnDisable()
    {
        Score.OnValueChanged -= OnScoreChanged;
    }

    private void OnScoreChanged(int oldScore, int newScore)
    {
        // Optionally update UI or other elements here
        Debug.Log($"Score changed from {oldScore} to {newScore}");
    }
}
