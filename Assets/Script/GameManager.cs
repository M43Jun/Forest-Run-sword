using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// GameManager singleton untuk mengatur skor dan state game (menang/kalah).
/// 
/// Setup:
/// - Buat Empty GameObject bernama "GameManager", attach script ini.
/// - Buat UI Canvas dengan 3 Text (scoreText, gameOverText, winText).
/// - Drag Text ke field di Inspector.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text gameOverText;
    [SerializeField] private Text winText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private Text attemptText;

    private int score = 0;
    private int attempts = 1;
    private bool isGameOver = false;

    void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.volume = PlayerPrefs.GetInt("BGM_Muted", 0) == 1 ? 0f : 1f;

        // Sembunyikan teks game over dan win di awal
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        if (winText != null) winText.gameObject.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        UpdateScoreUI();
        UpdateAttemptUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }
    }

    /// <summary>
    /// Tambahkan skor saat enemy dikalahkan.
    /// </summary>
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    /// <summary>
    /// Panggil saat player mati. Reset skor.
    /// </summary>
    public void OnPlayerDie()
    {
        score = 0;
        attempts++;
        UpdateScoreUI();
        UpdateAttemptUI();
    }

    /// <summary>
    /// Panggil saat player mencapai finish.
    /// </summary>
    public void OnGameWin()
    {
        if (isGameOver) return;

        isGameOver = true;
        Time.timeScale = 0f; // Pause game

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = "LEVEL COMPLETE!\nScore: " + score + "  |  Attempt: " + attempts + "\nPress [R] or Click Restart";
        }
    }

    /// <summary>
    /// Restart level (panggil dari tombol restart jika perlu).
    /// </summary>
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        SceneManager.LoadScene("MainMenu");
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    private void UpdateAttemptUI()
    {
        if (attemptText != null)
        {
            attemptText.text = "Attempt: " + attempts;
        }
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
}

