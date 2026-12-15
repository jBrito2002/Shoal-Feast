using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [Header("Dimensiones del Escenario")]
    public float worldWidth = 80f;
    public float worldHeight = 44f;

    [Header("Progresión y Reglas del Nivel")]
    public int startingLives = 3;
    public int winScore = 5000;
    public int[] stageThresholds = { 0, 10, 50, 500, 5000 };
    public string nextLevelName = "Level2";
    public string mainMenuName = "MainMenu";
    public bool isFirstLevel = false;
    public bool isFinalLevel = false;

    [Header("Referencias de Escena y UI")]
    public PlayerController player;
    public TMP_Text scoreText;
    public TMP_Text stageText;
    public TMP_Text livesText;
    public GameObject levelCompletePanel;
    public GameObject gameOverPanel;

    private int currentScore = 0;
    private int currentLives;
    private int snapshotScore;
    private float snapshotTime;
    private int snapshotFish;

    public bool IsGameEnded { get; private set; }

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentLives = startingLives;
        IsGameEnded = false;

        if (isFirstLevel)
            GameSessionState.Instance.ResetSession();

        snapshotScore = GameSessionState.Instance.totalScore;
        snapshotTime = GameSessionState.Instance.totalTime;
        snapshotFish = GameSessionState.Instance.totalFishEaten;

        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (!IsGameEnded)
        {
            GameSessionState.Instance.totalTime += Time.deltaTime;
        }
    }

    public void AddScore(int points)
    {
        if (IsGameEnded) return;

        currentScore += points;
        GameSessionState.Instance.totalScore += points;
        GameSessionState.Instance.totalFishEaten++;

        int targetStage = 1;
        for (int i = 0; i < stageThresholds.Length; i++)
        {
            if (currentScore >= stageThresholds[i])
                targetStage = i + 1;
        }

        if (player != null && targetStage > player.currentStage)
        {
            player.EvolveTo(targetStage);
        }

        UpdateUI();

        if (currentScore >= winScore)
        {
            IsGameEnded = true;
            if (currentScore > winScore && scoreText != null)
                scoreText.text = $"Puntos: {winScore}";
            if (levelCompletePanel != null) levelCompletePanel.SetActive(true);
        }
    }

    public void OnPlayerEaten()
    {
        if (IsGameEnded) return;

        currentLives--;
        UpdateUI();

        if (currentLives <= 0)
        {
            IsGameEnded = true;
            AudioManager.PlayLose();
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
        }
        else
        {
            StartCoroutine(RespawnRoutine());
        }
    }

    IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(1.2f);
        if (!IsGameEnded && player != null)
        {
            player.Respawn(GetSafeSpawnPosition());
        }
    }

    Vector2 GetSafeSpawnPosition()
    {
        Vector2 bestPos = Vector2.zero;
        float bestDist = -1f;
        float halfW = worldWidth * 0.5f - 3f;
        float halfH = worldHeight * 0.5f - 3f;

        for (int i = 0; i < 15; i++)
        {
            Vector2 candidate = new Vector2(Random.Range(-halfW, halfW), Random.Range(-halfH, halfH));
            float minPredatorDist = float.MaxValue;

            foreach (var fish in EdibleFish.ActiveFish)
            {
                if (fish != null && player != null && fish.requiredStage > player.currentStage)
                {
                    float d = Vector2.Distance(candidate, fish.transform.position);
                    if (d < minPredatorDist) minPredatorDist = d;
                }
            }

            if (minPredatorDist > bestDist)
            {
                bestDist = minPredatorDist;
                bestPos = candidate;
            }
        }
        return bestPos;
    }

    public Vector2 ClampToWorld(Vector2 pos, Vector2 halfSize)
    {
        float maxX = Mathf.Max(0f, worldWidth * 0.5f - halfSize.x);
        float maxY = Mathf.Max(0f, worldHeight * 0.5f - halfSize.y);
        pos.x = Mathf.Clamp(pos.x, -maxX, maxX);
        pos.y = Mathf.Clamp(pos.y, -maxY, maxY);
        return pos;
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Puntos: {currentScore}";

        if (stageText != null && player != null)
            stageText.text = $"Etapa: {player.currentStage}";

        if (livesText != null)
            livesText.text = $"Vidas: {currentLives}";
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        GameSessionState.Instance.RestoreSnapshot(snapshotScore, snapshotTime, snapshotFish);
        AudioManager.PlayLose();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        if (isFinalLevel || string.IsNullOrEmpty(nextLevelName))
        {
            LoadMainMenu();
            return;
        }
        SceneManager.LoadScene(nextLevelName);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        GameSessionState.Instance.ResetSession();
        SceneManager.LoadScene(mainMenuName);
    }
}
