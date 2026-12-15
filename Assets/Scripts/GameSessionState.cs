using UnityEngine;

public class GameSessionState : MonoBehaviour
{
    private static GameSessionState instance;

    public static GameSessionState Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("GameSessionState");
                instance = go.AddComponent<GameSessionState>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    public int totalScore;
    public float totalTime;
    public int totalFishEaten;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ResetSession()
    {
        totalScore = 0;
        totalTime = 0f;
        totalFishEaten = 0;
    }

    public void RestoreSnapshot(int score, float time, int fishEaten)
    {
        totalScore = score;
        totalTime = time;
        totalFishEaten = fishEaten;
    }

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(totalTime / 60f);
        int seconds = Mathf.FloorToInt(totalTime % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
}
