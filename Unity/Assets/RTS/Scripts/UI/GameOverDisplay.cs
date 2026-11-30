using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverDisplay : MonoBehaviour
{
    [SerializeField] private GameObject displayParent = null;
    [SerializeField] private TMP_Text winnerNameText = null;

    private void Start()
    {
        if (displayParent != null) displayParent.SetActive(false);
        GameState.OnGameOver += HandleGameOver;
    }

    private void OnDestroy()
    {
        GameState.OnGameOver -= HandleGameOver;
    }

    public void RestartGame()
    {
        GameState.Reset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void HandleGameOver(RTSGameResult result)
    {
        if (winnerNameText != null)
        {
            winnerNameText.text = result == RTSGameResult.PlayerVictory
                ? "Victory!"
                : "Defeat!";
        }

        if (displayParent != null) displayParent.SetActive(true);
    }
}
