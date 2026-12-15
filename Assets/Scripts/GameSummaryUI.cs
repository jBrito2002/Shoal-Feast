using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameSummaryUI : MonoBehaviour
{
    public TMP_Text finalScoreText;
    public TMP_Text finalTimeText;
    public TMP_Text finalFishText;
    public string mainMenuName = "MainMenu";

    void OnEnable()
    {
        GameSessionState state = GameSessionState.Instance;

        if (finalScoreText != null)
            finalScoreText.text = $"Puntaje Total: {state.totalScore}";

        if (finalTimeText != null)
            finalTimeText.text = $"Tiempo Total: {state.GetFormattedTime()}";

        if (finalFishText != null)
            finalFishText.text = $"Peces Comidos: {state.totalFishEaten}";
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        GameSessionState.Instance.ResetSession();
        SceneManager.LoadScene(mainMenuName);
    }
}
