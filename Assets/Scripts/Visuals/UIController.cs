using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIController : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text roundText;
    [SerializeField] GameObject summaryPanel;
    [SerializeField] TMP_Text summaryText;

    int score;
    int wrongClicks;
    int currentRound;

    void OnEnable()
    {
        EventBus.RoundCompleted += OnRoundCompleted;
        EventBus.RoundStarted += OnRoundStarted;
        EventBus.EndRun += OnEndRun;          
    }

    void OnDisable()
    {
        EventBus.RoundCompleted -= OnRoundCompleted;
        EventBus.RoundStarted -= OnRoundStarted;
        EventBus.EndRun -= OnEndRun;
    }

    void OnRoundStarted(int round)
    {
        currentRound = round;
        roundText.text = $"Round: {round}";
    }

    void OnRoundCompleted(bool correct, float reactionTime)
    {
        if (correct)
        {
            int gained = Mathf.RoundToInt(100 * (1f - reactionTime / 3f));
            gained = Mathf.Max(gained, 5);
            score += gained;
        }
        else
        {
            wrongClicks++;
            score -= 25;
        }

        scoreText.text = $"Score: {score}";
    }

    
    void OnEndRun()
    {
        Time.timeScale = 0f;
        summaryPanel.SetActive(true);

        summaryText.text =
            $"Rounds Played: {currentRound}\n" +
            $"Final Score: {score}\n" +
            $"Wrong Clicks: {wrongClicks}";
    }

    public void StopGame()
    {
        EventBus.EndRun?.Invoke();
    }

    
    public void ResetGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
