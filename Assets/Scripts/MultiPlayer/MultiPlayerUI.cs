using UnityEngine;

public class MultiPlayerUI : MonoBehaviour
{
    public GameObject multiPlayerCanvas;

    public void ShowMultiPlayerCanvas()
    {
        multiPlayerCanvas.SetActive(true);
        NetworkGameManager.Instance.isFirstCalled = false;
        GameState.ismultiplayer = true;
    }

    public void HideMultiPlayerCanvas()
    {
        multiPlayerCanvas.SetActive(false);
    }
}
