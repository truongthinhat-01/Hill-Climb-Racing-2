using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance;

    [Header("Panels")]
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    [SerializeField, Range(0.1f, 5f)] private float _fuelDrainSpeed = 1f;
    [SerializeField] private Image _fuelImage;
    [SerializeField] private Gradient _fuelGradient;
    [SerializeField] private float _maxFuelAmount = 100f;
    private float _currenFuelAmount;
    

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    private void Start()
    {
        _currenFuelAmount = _maxFuelAmount;
        UpdateUI();
    }
    private void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(input) > 0.01f)
        {
            _currenFuelAmount -= Time.deltaTime * _fuelDrainSpeed;
            _currenFuelAmount = Mathf.Clamp(_currenFuelAmount, 0f, _maxFuelAmount);
        }

        UpdateUI();
        if (_currenFuelAmount <= 0f)
        {
            GameManager.instance.GameOver();
        }


    }
    private void UpdateUI()
    {
        _fuelImage.fillAmount = (_currenFuelAmount / _maxFuelAmount);
        _fuelImage.color = _fuelGradient.Evaluate(_fuelImage.fillAmount);
    }
    public void FuelFull()
    {
        _currenFuelAmount = _maxFuelAmount;
        UpdateUI();
    }

    public void ShowPausePanel()
    {
        pausePanel.SetActive(true);
        gameplayPanel.SetActive(false);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        gameplayPanel.SetActive(true);
        Time.timeScale = 1f;
    }

    public void ShowGameOverPanel()
    {
        gameOverPanel.SetActive(true);
        gameplayPanel.SetActive(false);
        Time.timeScale = 0f;
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
   
}
