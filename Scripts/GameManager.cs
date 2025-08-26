using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int CoinCount { get; private set; }
    [SerializeField] private GameObject _gameOverCanvas;

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        Time.timeScale = 1.0f;
    }


    public void ShowPausePanel(bool show)
    {
        pausePanel.SetActive(show);
        Time.timeScale = show ? 0 : 1;  // Dừng game khi pause
    }

    public void ShowGameOverPanel()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        // Load lại scene hoặc reset game
    }
    public void AddCoin(int amount)
    {
        CoinCount += amount;
        Debug.Log("Coin:" + CoinCount);
    }
    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void RestartGamet()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
