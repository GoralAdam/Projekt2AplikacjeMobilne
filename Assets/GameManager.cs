using UnityEngine;
using TMPro; // Used for UI Text
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Allows other scripts to easily talk to this one

    [Header("Game Settings")]
    public float gameDuration = 60f; // 60 seconds to play
    public int score = 0;

    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public GameObject gameOverPanel; // The UI panel that pops up at the end
    public TextMeshProUGUI finalScoreText;

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        gameOverPanel.SetActive(false); 
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

  
        gameDuration -= Time.deltaTime;
        
        if (gameDuration <= 0)
        {
            gameDuration = 0;
            EndGame();
        }

        UpdateUI();
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateUI();
    }

    public void SubtractScore(int amount)
    {
        if (isGameOver) return;
        score -= amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        timerText.text = "Time: " + Mathf.Ceil(gameDuration).ToString(); 
    }

    private void EndGame()
    {
        isGameOver = true;
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Final Score: " + score;
        
        Time.timeScale = 0f; 
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}