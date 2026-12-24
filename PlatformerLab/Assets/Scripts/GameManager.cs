using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Transform player;
    [SerializeField] private float fallLimit = -8f;

    [Header("Interface")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text endTitle;

    [Header("Audio")]
    [SerializeField] private AudioClip loseClip;
    [SerializeField] private AudioClip winClip;

    // lives system:
    [Header("Health")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float damageCooldown = 0.8f;
    [SerializeField] private HeartsHUD heartsHUD;

    private int lives;
    private float lastDamageTime = -999f;


    private int score;
    private bool gameOver;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Time.timeScale = 1f;   // a restart arrives here from a frozen game
    }

    void Start()
    {
        // lives system:
        lives = maxLives;
        heartsHUD?.SetLives(lives);
        ShowScore();

    }

    void Update()
    {
        if (!gameOver && player.position.y < fallLimit)
        {
            PlayerDied();
        }
    }

    public void AddScore(int points)
    {
        score += points;
        ShowScore();
    }

    public void PlayerDied()
    {
        EndGame("Game over", loseClip);
    }

    public void LevelComplete()
    {
        EndGame("Level complete!", winClip);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void EndGame(string title, AudioClip clip)
    {
        if (gameOver) return;
        gameOver = true;
        endTitle.text = title;
        endPanel.SetActive(true);
        AudioManager.Instance.PlaySfx(clip);
        Time.timeScale = 0f;
    }

    private void ShowScore()
    {
        scoreText.text = $"Score: {score}";
    }

    // lives system:
    public void TakeDamage(int amount = 1)
    {
        if (gameOver) return;
        if (Time.time - lastDamageTime < damageCooldown) return;

        lastDamageTime = Time.time;
        lives = Mathf.Max(0, lives - amount);
        heartsHUD?.SetLives(lives);

        if (lives <= 0)
        {
            PlayerDied();
        }
    }

}
